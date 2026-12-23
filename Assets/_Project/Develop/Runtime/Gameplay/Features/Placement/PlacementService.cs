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
        private readonly Dictionary<PlacementType, IPlacementAbility> _abilities = new();
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly ICondition _canPlace;
        private readonly ReactiveVariable<PlacementType> _selected;
        private readonly WalletService _wallet;
        private readonly Vector2 _fieldHalfExtents;
        private readonly float _buildingExclusionRadius;

        private readonly ReactiveEvent _placed = new();

        private bool _isPlacing;

        public PlacementService(LevelConfig level, BuildingHolderService buildingHolder,
            IReadOnlyList<IPlacementAbility> abilities, PlacementType initialType, WalletService wallet,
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

            if (abilities == null || abilities.Count == 0)
                throw new ArgumentException("Placement requires at least one ability.", nameof(abilities));

            foreach (IPlacementAbility ability in abilities)
            {
                if (ability == null || ability.Cost <= 0)
                    throw new ArgumentException("Invalid placement ability.", nameof(abilities));

                _abilities.Add(ability.Type, ability);
            }

            GetAbility(initialType);

            _selected = new ReactiveVariable<PlacementType>(initialType);
        }

        public IReadOnlyEvent Placed => _placed;

        public IReadOnlyVariable<PlacementType> Selected => _selected;

        public int GetCost(PlacementType type) => GetAbility(type).Cost;

        public void Select(PlacementType type)
        {
            if (_isPlacing || _canPlace.Evaluate() == false)
                return;

            GetAbility(type);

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

            IPlacementAbility ability = GetAbility(_selected.Value);
            int cost = ability.Cost;

            if (IsPlacementAllowed(position, building.Transform.position) == false)
                return false;

            if (_wallet.TrySpend(CurrencyTypes.Gold, cost) == false)
                return false;

            CreatePaidEntity(ability, position, cost);
            NotifyPlaced();

            return true;
        }

        private void CreatePaidEntity(IPlacementAbility ability, Vector3 position, int cost)
        {
            Entity entity = null;

            try
            {
                entity = ability.Create(position);

                if (entity == null || entity.IsInit == false || _entitiesLifeContext.Entities.Contains(entity) == false)
                    throw new InvalidOperationException("Placement ability must create a registered and initialized entity.");
            }
            catch
            {
                try
                {
                    if (entity != null)
                        _entitiesLifeContext.Release(entity);
                }
                finally
                {
                    _wallet.Add(CurrencyTypes.Gold, cost);
                }

                throw;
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

        private IPlacementAbility GetAbility(PlacementType type)
        {
            if (_abilities.TryGetValue(type, out IPlacementAbility ability) == false)
                throw new ArgumentOutOfRangeException(nameof(type), type, "Placement type is not registered.");

            return ability;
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
    }
}
