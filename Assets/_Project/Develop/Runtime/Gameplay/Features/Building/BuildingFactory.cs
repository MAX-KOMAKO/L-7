using Assets._Project.Develop.Runtime.Configs.Gameplay.Building;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.StatsFeature;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagment;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Building
{
    public class BuildingFactory
    {
        private const float PercentBase = 100f;

        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly BuildingHolderService _buildingHolder;
        private readonly ConfigsProviderService _configsProvider;
        private readonly IReadOnlyPermanentUpgrades _upgrades;
        private bool _isCreating;

        public BuildingFactory(
            EntitiesFactory entitiesFactory,
            EntitiesLifeContext entitiesLifeContext,
            BuildingHolderService buildingHolder,
            ConfigsProviderService configsProvider, IReadOnlyPermanentUpgrades upgrades)
        {
            _entitiesFactory = entitiesFactory;
            _entitiesLifeContext = entitiesLifeContext;
            _buildingHolder = buildingHolder;
            _configsProvider = configsProvider;
            _upgrades = upgrades;
        }

        public Entity Create(Vector3 position, LevelConfig config)
        {
            if (_isCreating || _buildingHolder.Building != null)
            {
                throw new InvalidOperationException("A building is already being created or registered for this session.");
            }

            _isCreating = true;

            try
            {
                PlayerExplosionConfig explosionConfig = _configsProvider.GetConfig<PlayerExplosionConfig>();
                float percent = _upgrades.GetPercent(PermanentUpgradeType.ClickDamage);

                if (float.IsFinite(percent) == false || percent < 0)
                    throw new InvalidOperationException("Invalid explosion damage bonus.");

                Entity building = _entitiesFactory.CreateBuilding(position, config, explosionConfig);

                if (percent > 0)
                {
                    float multiplier = 1 + percent / PercentBase;
                    building.StatsEffects.Add(new StatsEffect(StatTypes.Damage, damage => damage * multiplier));
                }

                _entitiesLifeContext.Add(building);
                return building;
            }
            finally
            {
                _isCreating = false;
            }
        }
    }
}
