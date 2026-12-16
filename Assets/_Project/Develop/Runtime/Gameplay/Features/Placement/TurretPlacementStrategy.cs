using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Placement
{
    public class TurretPlacementStrategy : IPlacementStrategy
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly TurretConfig _config;

        public TurretPlacementStrategy(EntitiesFactory entitiesFactory, TurretConfig config)
        {
            _entitiesFactory = entitiesFactory ?? throw new ArgumentNullException(nameof(entitiesFactory));

            if (config == null)
                throw new ArgumentNullException(nameof(config));

            _config = config;
            if (_config.HasValidSettings() == false || _config.Cost <= 0)
                throw new ArgumentException("Invalid turret placement configuration.", nameof(config));
        }

        public PlacementType Type => PlacementType.Turret;

        public int Cost => _config.Cost;

        public Entity Create(Vector3 position) => _entitiesFactory.CreateTurretFromValidatedConfig(position, _config);

        public void Deactivate(Entity entity)
        {
            try
            {
                entity.CurrentHealth.Value = 0;
            }
            finally
            {
                entity.IsDead.Value = true;
            }
        }
    }
}
