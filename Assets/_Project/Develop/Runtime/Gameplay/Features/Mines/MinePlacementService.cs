using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Mines;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Mines
{
    public class MinePlacementService
    {
        private readonly BuildingHolderService _buildingHolder;
        private readonly MineConfig _mineConfig;
        private readonly WalletService _wallet;
        private readonly EntitiesFactory _entitiesFactory;
        private readonly Vector2 _fieldHalfExtents;
        private readonly float _buildingExclusionRadius;

        private readonly ReactiveEvent _minePlaced = new();

        private bool _isPlacing;

        public MinePlacementService(LevelConfig level, BuildingHolderService buildingHolder, MineConfig mineConfig,
            WalletService wallet, EntitiesFactory entitiesFactory)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            _buildingHolder = buildingHolder ?? throw new ArgumentNullException(nameof(buildingHolder));
            _mineConfig = mineConfig ?? throw new ArgumentNullException(nameof(mineConfig));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _entitiesFactory = entitiesFactory ?? throw new ArgumentNullException(nameof(entitiesFactory));
            _fieldHalfExtents = level.FieldHalfExtents;
            _buildingExclusionRadius = level.BuildingExclusionRadius;

            if (IsPositiveFinite(_fieldHalfExtents.x) == false || IsPositiveFinite(_fieldHalfExtents.y) == false
                || IsPositiveFinite(_buildingExclusionRadius) == false
                || _buildingExclusionRadius > Mathf.Min(_fieldHalfExtents.x, _fieldHalfExtents.y))
            {
                throw new ArgumentException("Level has invalid mine placement bounds.", nameof(level));
            }

            _entitiesFactory.LoadMinePrefab(_mineConfig);
        }

        public IReadOnlyEvent MinePlaced => _minePlaced;

        public bool TryPlace(Vector3 position)
        {
            if (_isPlacing)
            {
                return false;
            }

            _isPlacing = true;

            try
            {
                Entity building = _buildingHolder.Building;

                if (building == null || building.IsInit == false || building.Transform == null)
                {
                    throw new InvalidOperationException("The building must be ready before placing mines.");
                }

                int cost = _mineConfig.Cost;

                if (IsPlacementAllowed(position, building.Transform.position) == false || _wallet.Enough(CurrencyTypes.Gold, cost) == false)
                {
                    return false;
                }

                _entitiesFactory.CreateMine(position, _mineConfig);
                _wallet.Spend(CurrencyTypes.Gold, cost);
                _minePlaced.Invoke();
                return true;
            }
            finally
            {
                _isPlacing = false;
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
