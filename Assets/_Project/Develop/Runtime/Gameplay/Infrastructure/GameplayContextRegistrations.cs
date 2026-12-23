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
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Puddles;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Mines;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression;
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
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.UI;
using Assets._Project.Develop.Runtime.UI.Core;
using UnityEngine;
using System;
using Assets._Project.Develop.Runtime.UI.Gameplay;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayContextRegistrations
    {
        public static void Process(DIContainer container, GameplayInputArgs args, Transform popupsLayer = null)
        {
            container.RegisterAsSingle(CreateEntitiesFactory);
            container.RegisterAsSingle(registrationContainer => registrationContainer.Resolve<PermanentUpgradesService>().CreateRunSnapshot());

            container.RegisterAsSingle(CreateEntitiesLifeContext);

            container.RegisterAsSingle(CreateCollidersRegistryService);
            container.RegisterAsSingle(CreateAreaTargetsFinder);

            container.RegisterAsSingle(CreateBrainsFactory);

            container.RegisterAsSingle(CreateAIBrainsContext);

            container.RegisterAsSingle(CreateMainHeroFactory);
            container.RegisterAsSingle(CreateEnemiesFactory);

            container.RegisterAsSingle(CreateStagesFactory);
            container.RegisterAsSingle(registrationContainer => CreateStageProviderService(registrationContainer, args));

            container.RegisterAsSingle(CreatePreperationTriggerService);

            container.RegisterAsSingle(CreateGameplayStatesFactory);

            var resting = new ReactiveVariable<bool>();
            container.RegisterAsSingle(registrationContainer => CreateGameplayStatesContext(registrationContainer, args, resting));

            container.RegisterAsSingle(CreateMainHeroHolderService).NonLazy();
            container.RegisterAsSingle(CreateBuildingHolderService).NonLazy();
            container.RegisterAsSingle(CreateBuildingFactory);

            container.RegisterAsSingle<IInputService>(CreateDesktopInput);

            container.RegisterAsSingle(CreateMonoEntitiesFactory).NonLazy();

            if (args.Level != null)
            {
                container.RegisterAsSingle(_ => args.Level);
                container.RegisterAsSingle<IPauseService>(CreateGameplayPauseService);
                container.RegisterAsSingle(registrationContainer => CreateRestTimer(registrationContainer, args.Level));
                container.RegisterAsSingle(registrationContainer => CreatePlacementService(registrationContainer, args.Level, resting));
                container.RegisterAsSingle(CreatePlacementSound).NonLazy();
                container.RegisterAsSingle(registrationContainer => CreateGameResultService(registrationContainer, args));
                container.RegisterAsSingle(registrationContainer => CreateRunExitService(registrationContainer, args));
                container.RegisterAsSingle(registrationContainer => new GameplayPresentersFactory(registrationContainer));
                container.RegisterAsSingle(registrationContainer => new GameplayPopupService(
                    registrationContainer.Resolve<ViewsFactory>(), registrationContainer.Resolve<ProjectPresentersFactory>(),
                    registrationContainer.Resolve<GameplayPresentersFactory>(), popupsLayer));
            }
        }

        private static GameplayPauseService CreateGameplayPauseService(DIContainer container)
        {
            return new GameplayPauseService(container.Resolve<IInputService>());
        }

        private static TimerService CreateRestTimer(DIContainer container, LevelConfig level)
            => container.Resolve<TimerServiceFactory>().Create(level.RestDuration);

        private static PlacementService CreatePlacementService(DIContainer container, LevelConfig level, IReadOnlyVariable<bool> resting)
        {
            EntitiesFactory entitiesFactory = container.Resolve<EntitiesFactory>();
            ConfigsProviderService configsProvider = container.Resolve<ConfigsProviderService>();
            IPauseService pauseService = container.Resolve<IPauseService>();

            IPlacementAbility[] abilities =
            {
                new MinePlacementAbility(entitiesFactory, configsProvider.GetConfig<MineConfig>()),
                new PuddlePlacementAbility(entitiesFactory, configsProvider.GetConfig<PuddleConfig>()),
                new TurretPlacementAbility(entitiesFactory, configsProvider.GetConfig<TurretConfig>())
            };

            ICondition canPlace = new FuncCondition(() => resting.Value && pauseService.IsPaused == false);

            return new PlacementService(
                level,
                container.Resolve<BuildingHolderService>(),
                abilities,
                PlacementType.Mine,
                container.Resolve<WalletService>(),
                container.Resolve<EntitiesLifeContext>(),
                canPlace);
        }

        private static PlacementSound CreatePlacementSound(DIContainer container)
            => new PlacementSound(container.Resolve<PlacementService>(), container.Resolve<IAudioPlayer>());

        private static GameResultService CreateGameResultService(DIContainer container, GameplayInputArgs args)
        {
            return new GameResultService(container.Resolve<PlayerStatsService>(), container.Resolve<WalletService>(),
                container.Resolve<PermanentUpgradesService>(), container.Resolve<RunBonusesSnapshot>(),
                container.Resolve<LevelsProgressionService>(), container.Resolve<StageProviderService>(), args.LevelNumber);
        }

        private static GameplayRunExitService CreateRunExitService(DIContainer container, GameplayInputArgs args)
        {
            LevelsListConfig campaign = container.Resolve<ResourcesAssetsLoader>()
                .Load<LevelsListConfig>(LevelsListConfig.CampaignCatalogPath);

            if (campaign == null)
                throw new InvalidOperationException("Missing L11 campaign catalog.");

            return new GameplayRunExitService(
                container.Resolve<GameResultService>(),
                container.Resolve<PlayerDataProvider>(),
                container.Resolve<SceneSwitcherService>(),
                container.Resolve<ICoroutinesPerformer>(),
                container.Resolve<LevelsProgressionService>(),
                container.Resolve<StageProviderService>(),
                container.Resolve<BuildingHolderService>(),
                args,
                campaign,
                container.Resolve<IPauseService>());
        }

        private static GameplayStatesContext CreateGameplayStatesContext(DIContainer container, GameplayInputArgs args, ReactiveVariable<bool> resting)
        {
            return new GameplayStatesContext(container.Resolve<GameplayStatesFactory>().CreateGameplayStateMachine(args, resting), resting);
        }

        private static GameplayStatesFactory CreateGameplayStatesFactory(DIContainer container)
        {
            return new GameplayStatesFactory(container);
        }

        private static MainHeroHolderService CreateMainHeroHolderService(DIContainer container)
        {
            return new MainHeroHolderService(container.Resolve<EntitiesLifeContext>());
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
                container.Resolve<ConfigsProviderService>(),
                container.Resolve<RunBonusesSnapshot>());
        }

        private static PreperationTriggerService CreatePreperationTriggerService(DIContainer container)
        {
            return new PreperationTriggerService(
                container.Resolve<EntitiesFactory>(),
                container.Resolve<EntitiesLifeContext>());
        }

        private static StageProviderService CreateStageProviderService(DIContainer container, GameplayInputArgs args)
        {
            return new StageProviderService(
                args.Level ?? container.Resolve<ConfigsProviderService>()
                    .GetConfig<LevelsListConfig>()
                    .GetBy(args.LevelNumber),
                container.Resolve<StagesFactory>());
        }

        private static StagesFactory CreateStagesFactory(DIContainer container)
        {
            return new StagesFactory(container);
        }

        private static EnemiesFactory CreateEnemiesFactory(DIContainer container)
        {
            return new EnemiesFactory(container);
        }

        private static MainHeroFactory CreateMainHeroFactory(DIContainer container)
        {
            return new MainHeroFactory(container);
        }

        private static DesktopInput CreateDesktopInput(DIContainer container)
        {
            return new DesktopInput(Camera.main);
        }

        private static AIBrainsContext CreateAIBrainsContext(DIContainer container)
        {
            return new AIBrainsContext();
        }

        private static BrainsFactory CreateBrainsFactory(DIContainer container)
        {
            return new BrainsFactory(container);
        }

        private static CollidersRegistryService CreateCollidersRegistryService(DIContainer container)
        {
            return new CollidersRegistryService();
        }

        private static AreaTargetsFinder CreateAreaTargetsFinder(DIContainer container)
        {
            return new AreaTargetsFinder(
                container.Resolve<CollidersRegistryService>(),
                container.Resolve<EntitiesLifeContext>());
        }

        private static MonoEntitiesFactory CreateMonoEntitiesFactory(DIContainer container)
        {
            return new MonoEntitiesFactory(
                container.Resolve<ResourcesAssetsLoader>(),
                container.Resolve<EntitiesLifeContext>(),
                container.Resolve<CollidersRegistryService>(),
                container.Resolve<IAudioPlayer>());
        }

        private static EntitiesLifeContext CreateEntitiesLifeContext(DIContainer container)
        {
            return new EntitiesLifeContext();
        }

        private static EntitiesFactory CreateEntitiesFactory(DIContainer container)
        {
            return new EntitiesFactory(container);
        }
    }
}
