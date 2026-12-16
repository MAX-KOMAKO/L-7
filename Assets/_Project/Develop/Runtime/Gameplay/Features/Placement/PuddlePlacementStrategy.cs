using Assets._Project.Develop.Runtime.Configs.Gameplay.Puddles;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Placement
{
    public class PuddlePlacementStrategy : IPlacementStrategy
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly PuddleConfig _config;

        public PuddlePlacementStrategy(EntitiesFactory entitiesFactory, PuddleConfig config)
        {
            _entitiesFactory = entitiesFactory ?? throw new ArgumentNullException(nameof(entitiesFactory));

            if (config == null)
                throw new ArgumentNullException(nameof(config));

            _config = config;
            if (_config.HasValidSettings() == false || _config.Cost <= 0)
                throw new ArgumentException("Invalid puddle placement configuration.", nameof(config));
        }

        public PlacementType Type => PlacementType.Puddle;

        public int Cost => _config.Cost;

        public Entity Create(Vector3 position) => _entitiesFactory.CreatePuddle(position, _config);

        public void Deactivate(Entity entity) => entity.IsPuddleActive.Value = false;
    }
}
