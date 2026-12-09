using Assets._Project.Develop.Runtime.Configs.Gameplay.Building;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagment;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Building
{
    public class BuildingFactory
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly BuildingHolderService _buildingHolder;
        private readonly ConfigsProviderService _configsProvider;
        private bool _isCreating;

        public BuildingFactory(
            EntitiesFactory entitiesFactory,
            EntitiesLifeContext entitiesLifeContext,
            BuildingHolderService buildingHolder,
            ConfigsProviderService configsProvider)
        {
            _entitiesFactory = entitiesFactory;
            _entitiesLifeContext = entitiesLifeContext;
            _buildingHolder = buildingHolder;
            _configsProvider = configsProvider;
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
                Entity building = _entitiesFactory.CreateBuilding(position, config, explosionConfig);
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
