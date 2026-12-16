using Assets._Project.Develop.Runtime.Configs.Gameplay.Mines;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Placement
{
    public class MinePlacementStrategy : IPlacementStrategy
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly MineConfig _config;
        private readonly MonoEntity _prefab;

        public MinePlacementStrategy(EntitiesFactory entitiesFactory, MineConfig config)
        {
            _entitiesFactory = entitiesFactory ?? throw new ArgumentNullException(nameof(entitiesFactory));

            if (config == null)
                throw new ArgumentNullException(nameof(config));

            _config = config;
            _prefab = _entitiesFactory.LoadMinePrefab(_config);
        }

        public PlacementType Type => PlacementType.Mine;

        public int Cost => _config.Cost;

        public Entity Create(Vector3 position) => _entitiesFactory.CreateMineFromValidatedPrefab(position, _config, _prefab);

        public void Deactivate(Entity entity) => entity.IsDead.Value = true;
    }
}
