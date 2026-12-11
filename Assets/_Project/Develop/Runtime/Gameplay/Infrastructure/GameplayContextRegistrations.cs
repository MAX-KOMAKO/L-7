using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.MainHero;
using Assets._Project.Develop.Runtime.Gameplay.Features.Mines;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Mines;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagment;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagment;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayContextRegistrations
    {
        public static void Process(DIContainer container, GameplayInputArgs args)
        {
            container.RegisterAsSingle(CreateEntitiesFactory);

            container.RegisterAsSingle(CreateEntitiesLifeContext);

            container.RegisterAsSingle(CreateCollidersRegistryService);
            container.RegisterAsSingle(CreateAreaTargetsFinder);

            container.RegisterAsSingle(CreateBrainsFactory);

            container.RegisterAsSingle(CreateAIBrainsContext);

            container.RegisterAsSingle(CreateMainHeroFactory);
            container.RegisterAsSingle(CreateEnemiesFactory);

            container.RegisterAsSingle(CreateStagesFactory);
            container.RegisterAsSingle(c => CreateStageProviderService(c, args));

            container.RegisterAsSingle(CreatePreperationTriggerService);

            container.RegisterAsSingle(CreateGameplayStatesFactory);

            container.RegisterAsSingle(c => CreateGameplayStatesContext(c, args));

            container.RegisterAsSingle(CreateMainHeroHolderService).NonLazy();
            container.RegisterAsSingle(CreateBuildingHolderService).NonLazy();
            container.RegisterAsSingle(CreateBuildingFactory);

            container.RegisterAsSingle<IInputService>(CreateDesktopInput);

            container.RegisterAsSingle(CreateMonoEntitiesFactory).NonLazy();

            if (args.Level != null)
            {
                container.RegisterAsSingle(_ => args.Level);
                container.RegisterAsSingle<IPauseService>(CreateGameplayPauseService);
                container.RegisterAsSingle(c => CreateRestTimer(c, args.Level));
                container.RegisterAsSingle(c => CreateMinePlacementService(c, args.Level));
                container.RegisterAsSingle(CreateMinePlacedSound).NonLazy();
                container.RegisterAsSingle(CreateGameResultService);
            }
        }

        private static GameplayPauseService CreateGameplayPauseService(DIContainer container)
        {
            return new GameplayPauseService(
                container.Resolve<EntitiesLifeContext>(),
                container.Resolve<IInputService>());
        }

        private static TimerService CreateRestTimer(DIContainer container, LevelConfig level)
            => container.Resolve<TimerServiceFactory>().Create(level.RestDuration);

        private static MinePlacementService CreateMinePlacementService(DIContainer container, LevelConfig level)
        {
            return new MinePlacementService(
                level,
                container.Resolve<BuildingHolderService>(),
                container.Resolve<ConfigsProviderService>().GetConfig<MineConfig>(),
                container.Resolve<WalletService>(),
                container.Resolve<EntitiesFactory>());
        }

        private static MinePlacedSound CreateMinePlacedSound(DIContainer container)
            => new MinePlacedSound(container.Resolve<MinePlacementService>(), container.Resolve<IAudioPlayer>());

        private static GameResultService CreateGameResultService(DIContainer container)
        {
            return new GameResultService(
                container.Resolve<PlayerStatsService>(),
                container.Resolve<WalletService>(),
                container.Resolve<PlayerDataProvider>(),
                container.Resolve<SceneSwitcherService>(),
                container.Resolve<ICoroutinesPerformer>());
        }

        private static GameplayStatesContext CreateGameplayStatesContext(DIContainer c, GameplayInputArgs args)
        {
            var resting = new ReactiveVariable<bool>();
            return new GameplayStatesContext(c.Resolve<GameplayStatesFactory>().CreateGameplayStateMachine(args, resting), resting);
        }

        private static GameplayStatesFactory CreateGameplayStatesFactory(DIContainer c)
        {
            return new GameplayStatesFactory(c);
        }

        private static MainHeroHolderService CreateMainHeroHolderService(DIContainer c)
        {
            return new MainHeroHolderService(c.Resolve<EntitiesLifeContext>());
        }

        private static BuildingHolderService CreateBuildingHolderService(DIContainer container)
        {
            return new BuildingHolderService(container.Resolve<EntitiesLifeContext>());
        }

        private static BuildingFactory CreateBuildingFactory(DIContainer container)
        {
            return new BuildingFactory(
                container.Resolve<EntitiesFactory>(),
                container.Resolve<EntitiesLifeContext>(),
                container.Resolve<BuildingHolderService>(),
                container.Resolve<ConfigsProviderService>());
        }

        private static PreperationTriggerService CreatePreperationTriggerService(DIContainer c)
        {
            return new PreperationTriggerService(
                c.Resolve<EntitiesFactory>(),
                c.Resolve<EntitiesLifeContext>());
        }

        private static StageProviderService CreateStageProviderService(DIContainer c, GameplayInputArgs args)
        {
            return new StageProviderService(
                args.Level ?? c.Resolve<ConfigsProviderService>().GetConfig<LevelsListConfig>().GetBy(args.LevelNumber),
                c.Resolve<StagesFactory>());
        }

        private static StagesFactory CreateStagesFactory(DIContainer c)
        {
            return new StagesFactory(c);
        }

        private static EnemiesFactory CreateEnemiesFactory(DIContainer c)
        {
            return new EnemiesFactory(c);
        }

        private static MainHeroFactory CreateMainHeroFactory(DIContainer c)
        {
            return new MainHeroFactory(c);
        }

        private static DesktopInput CreateDesktopInput(DIContainer c)
        {
            return new DesktopInput(Camera.main);
        }

        private static AIBrainsContext CreateAIBrainsContext(DIContainer c)
        {
            return new AIBrainsContext();
        }

        private static BrainsFactory CreateBrainsFactory(DIContainer c)
        {
            return new BrainsFactory(c);
        }

        private static CollidersRegistryService CreateCollidersRegistryService(DIContainer c)
        {
            return new CollidersRegistryService();
        }

        private static AreaTargetsFinder CreateAreaTargetsFinder(DIContainer container)
        {
            return new AreaTargetsFinder(
                container.Resolve<CollidersRegistryService>(),
                container.Resolve<EntitiesLifeContext>());
        }

        private static MonoEntitiesFactory CreateMonoEntitiesFactory(DIContainer c)
        {
            return new MonoEntitiesFactory(
                c.Resolve<ResourcesAssetsLoader>(),
                c.Resolve<EntitiesLifeContext>(),
                c.Resolve<CollidersRegistryService>(),
                c.Resolve<IAudioPlayer>());
        }

        private static EntitiesLifeContext CreateEntitiesLifeContext(DIContainer c)
        {
            return new EntitiesLifeContext();
        }

        private static EntitiesFactory CreateEntitiesFactory(DIContainer c)
        {
            return new EntitiesFactory(c);
        }
    }
}
