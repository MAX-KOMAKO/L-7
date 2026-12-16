using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Placement
{
    public class PlacementService
    {
        private readonly BuildingHolderService _buildingHolder;
        private readonly Dictionary<PlacementType, IPlacementStrategy> _strategies = new();
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly ICondition _canPlace;
        private readonly ReactiveVariable<PlacementType> _selected;
        private readonly WalletService _wallet;
        private readonly Vector2 _fieldHalfExtents;
        private readonly float _buildingExclusionRadius;

        private readonly ReactiveEvent _placed = new();

        private bool _isPlacing;

        public PlacementService(LevelConfig level, BuildingHolderService buildingHolder,
            IReadOnlyList<IPlacementStrategy> strategies, PlacementType initialType, WalletService wallet,
            EntitiesLifeContext entitiesLifeContext, ICondition canPlace)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            _buildingHolder = buildingHolder ?? throw new ArgumentNullException(nameof(buildingHolder));
            _entitiesLifeContext = entitiesLifeContext ?? throw new ArgumentNullException(nameof(entitiesLifeContext));
            _canPlace = canPlace ?? throw new ArgumentNullException(nameof(canPlace));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _fieldHalfExtents = level.FieldHalfExtents;
            _buildingExclusionRadius = level.BuildingExclusionRadius;

            if (IsPositiveFinite(_fieldHalfExtents.x) == false || IsPositiveFinite(_fieldHalfExtents.y) == false
                || IsPositiveFinite(_buildingExclusionRadius) == false
                || _buildingExclusionRadius > Mathf.Min(_fieldHalfExtents.x, _fieldHalfExtents.y))
            {
                throw new ArgumentException("Level has invalid placement bounds.", nameof(level));
            }

            if (strategies == null || strategies.Count == 0)
                throw new ArgumentException("Placement requires at least one strategy.", nameof(strategies));

            foreach (IPlacementStrategy strategy in strategies)
            {
                if (strategy == null || strategy.Cost <= 0)
                    throw new ArgumentException("Invalid placement strategy.", nameof(strategies));

                _strategies.Add(strategy.Type, strategy);
            }

            GetStrategy(initialType);
            _selected = new ReactiveVariable<PlacementType>(initialType);
        }

        public IReadOnlyEvent Placed => _placed;

        public IReadOnlyVariable<PlacementType> Selected => _selected;

        public int GetCost(PlacementType type) => GetStrategy(type).Cost;

        public void Select(PlacementType type)
        {
            if (_isPlacing || _canPlace.Evaluate() == false)
                return;

            GetStrategy(type);
            _selected.Value = type;
        }

        public bool TryPlace(Vector3 position)
        {
            if (_isPlacing || _canPlace.Evaluate() == false)
                return false;

            _isPlacing = true;

            try
            {
                return TryPlaceSelected(position);
            }
            finally
            {
                _isPlacing = false;
            }
        }

        private bool TryPlaceSelected(Vector3 position)
        {
            Entity building = _buildingHolder.Building;

            if (building == null || building.IsInit == false || building.Transform == null
                || building.CurrentHealth.Value <= 0)
                return false;

            IPlacementStrategy strategy = GetStrategy(_selected.Value);
            int cost = strategy.Cost;

            if (IsPlacementAllowed(position, building.Transform.position) == false
                || _wallet.HasEnoughCurrency(CurrencyTypes.Gold, cost) == false)
                return false;

            Entity placed = strategy.Create(position);

            if (TryPayForPlacement(strategy, placed, cost) == false)
                return false;

            NotifyPlaced();
            return true;
        }

        private bool TryPayForPlacement(IPlacementStrategy strategy, Entity entity, int cost)
        {
            bool paid = false;

            try
            {
                if (entity == null || entity.IsInit == false || _entitiesLifeContext.Entities.Contains(entity) == false)
                    throw new InvalidOperationException("Placement strategy must create a registered and initialized entity.");

                if (_canPlace.Evaluate())
                    paid = _wallet.TrySpend(CurrencyTypes.Gold, cost);

                return paid;
            }
            finally
            {
                if (paid == false && entity != null)
                    CancelPlacement(strategy, entity);
            }
        }

        private void NotifyPlaced()
        {
            try
            {
                _placed.Invoke();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private IPlacementStrategy GetStrategy(PlacementType type)
        {
            if (_strategies.TryGetValue(type, out IPlacementStrategy strategy) == false)
                throw new ArgumentOutOfRangeException(nameof(type), type, "Placement type is not registered.");

            return strategy;
        }

        private void CancelPlacement(IPlacementStrategy strategy, Entity entity)
        {
            try
            {
                strategy.Deactivate(entity);
            }
            finally
            {
                _entitiesLifeContext.Release(entity);
            }
        }

        private bool IsPlacementAllowed(Vector3 position, Vector3 buildingPosition)
        {
            if (position.y != 0 || float.IsFinite(position.x) == false || float.IsFinite(position.z) == false)
            {
                return false;
            }

            Vector2 offset = new Vector2(position.x - buildingPosition.x, position.z - buildingPosition.z);

            return Mathf.Abs(offset.x) <= _fieldHalfExtents.x
                && Mathf.Abs(offset.y) <= _fieldHalfExtents.y
                && offset.sqrMagnitude >= _buildingExclusionRadius * _buildingExclusionRadius;
        }

        private static bool IsPositiveFinite(float value) => float.IsFinite(value) && value > 0;
    }
}
