using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Stages;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Gameplay.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature
{
    public class StagesFactory
    {
        private readonly DIContainer _container;

        public StagesFactory(DIContainer container)
        {
            _container = container;
        }

        public IStage Create(StageConfig stageConfig, LevelConfig levelConfig = null)
        {
            switch (stageConfig)
            {
                case WaveStageConfig waveStageConfig:
                    if (levelConfig == null)
                    {
                        throw new ArgumentNullException(nameof(levelConfig));
                    }

                    return new WaveStage(
                        waveStageConfig,
                        levelConfig,
                        _container.Resolve<EnemiesFactory>(),
                        _container.Resolve<EntitiesLifeContext>(),
                        _container.Resolve<BuildingHolderService>(),
                        new FirstEnemiesDamageEffect(_container.Resolve<RunBonusesSnapshot>()));

                case ClearAllEnemiesStageConfig clearAllEnemiesStageConfig:
                    return new ClearAllEnemiesStage(
                        clearAllEnemiesStageConfig,
                        _container.Resolve<EnemiesFactory>(),
                        _container.Resolve<EntitiesLifeContext>());

                default:
                    throw new ArgumentException($"Not supported {stageConfig?.GetType()} type config");
            }
        }
    }
}
