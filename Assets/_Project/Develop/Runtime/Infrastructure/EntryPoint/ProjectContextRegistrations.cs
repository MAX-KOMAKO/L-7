using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagment;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagment;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataRepository;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.KeysStorage;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.Serializers;
using Assets._Project.Develop.Runtime.Utilities.LoadingScreen;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Configs.Meta.DiamondShop;
using Assets._Project.Develop.Runtime.Meta.Features.DiamondShop;
using Assets._Project.Develop.Runtime.Meta.Features.Purchases;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._Project.Develop.Runtime.Infrastructure.EntryPoint
{
    public class ProjectContextRegistrations
    {
        private const string AudioManagerPath = "Utilities/AudioManager";
        private const string CoroutinesPerformerPath = "Utilities/CoroutinesPerformer";
        private const string StandardLoadingScreenPath = "Utilities/StandardLoadingScreen";
        private const string SaveFileExtension = "json";

        public static void Process(DIContainer container)
        {
            container.RegisterAsSingle<ICoroutinesPerformer>(CreateCoroutinesPerformer);

            container.RegisterAsSingle(CreateConfigsProviderService);

            container.RegisterAsSingle(CreateResourcesAssetsLoader);
            container.RegisterAsSingle(CreateGamePreferences).NonLazy();
            container.RegisterAsSingle(CreateLocalizationService);
            container.RegisterAsSingle<IAudioPlayer>(CreateAudioPlayer).NonLazy();

            container.RegisterAsSingle(CreateSceneLoaderService);

            container.RegisterAsSingle(CreateSceneSwitcherService);

            container.RegisterAsSingle<ILoadingScreen>(CreateLoadingScreen);

            container.RegisterAsSingle(CreateWalletService).NonLazy();
            container.RegisterAsSingle(CreatePlayerStatsService).NonLazy();
            container.RegisterAsSingle(CreatePurchaseSaveCoordinator);
            container.RegisterAsSingle<IPurchaseProvider>(CreatePurchaseProvider);
            container.RegisterAsSingle(CreateDiamondShopService);
            container.RegisterAsSingle(CreatePermanentUpgradesService).NonLazy();

            container.RegisterAsSingle(CreatePlayerDataProvider);

            container.RegisterAsSingle(CreateProjectPresentersFactory);

            container.RegisterAsSingle(CreateViewsFactory);

            container.RegisterAsSingle(CreateTimerService);

            container.RegisterAsSingle<ISaveLoadSerivce>(CreateSaveLoadService);

            container.RegisterAsSingle(CreateLevelsProgressionService).NonLazy();
        }

        private static GamePreferences CreateGamePreferences(DIContainer container) => new GamePreferences();

        private static LocalizationService CreateLocalizationService(DIContainer container)
            => new LocalizationService(container.Resolve<GamePreferences>());

        private static IAudioPlayer CreateAudioPlayer(DIContainer container)
        {
            try
            {
                AudioManager prefab = container.Resolve<ResourcesAssetsLoader>().Load<AudioManager>(AudioManagerPath);

                if (prefab != null && prefab.transform.parent == null && prefab.gameObject.activeSelf)
                {
                    AudioManager manager = Object.Instantiate(prefab);
                    manager.Configure(container.Resolve<GamePreferences>());
                    return manager;
                }

                Debug.LogWarning($"Префаб AudioManager отсутствует или некорректен по пути Resources '{AudioManagerPath}'. Звук отключён.");
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Не удалось создать AudioManager: {exception.Message}");
            }

            return new SilentAudioPlayer();
        }

        private static TimerServiceFactory CreateTimerService(DIContainer container)
            => new TimerServiceFactory(container);

        private static LevelsProgressionService CreateLevelsProgressionService(DIContainer container)
            => new LevelsProgressionService(container.Resolve<PlayerDataProvider>());

        private static ViewsFactory CreateViewsFactory(DIContainer container)
            => new ViewsFactory(container.Resolve<ResourcesAssetsLoader>(), container.Resolve<LocalizationService>());

        private static ProjectPresentersFactory CreateProjectPresentersFactory(DIContainer container)
            => new ProjectPresentersFactory(container);

        private static PlayerStatsService CreatePlayerStatsService(DIContainer container)
            => new PlayerStatsService(container.Resolve<PlayerDataProvider>());

        private static PermanentUpgradesService CreatePermanentUpgradesService(DIContainer container)
            => new PermanentUpgradesService(container.Resolve<WalletService>(), container.Resolve<PlayerDataProvider>(),
                container.Resolve<ConfigsProviderService>(), container.Resolve<PurchaseSaveCoordinator>());

        private static PurchaseSaveCoordinator CreatePurchaseSaveCoordinator(DIContainer container)
            => new PurchaseSaveCoordinator(container.Resolve<PlayerDataProvider>(), container.Resolve<ICoroutinesPerformer>());

        private static IPurchaseProvider CreatePurchaseProvider(DIContainer container)
            => new SimulatedPurchaseProvider(container.Resolve<ICoroutinesPerformer>());

        private static DiamondShopService CreateDiamondShopService(DIContainer container)
            => new DiamondShopService(container.Resolve<ConfigsProviderService>().GetConfig<DiamondShopConfig>(),
                container.Resolve<WalletService>(), container.Resolve<IPurchaseProvider>(), container.Resolve<PurchaseSaveCoordinator>());

        private static PlayerDataProvider CreatePlayerDataProvider(DIContainer container)
            => new PlayerDataProvider(container.Resolve<ISaveLoadSerivce>(), container.Resolve<ConfigsProviderService>());

        private static SaveLoadService CreateSaveLoadService(DIContainer container)
        {
            IDataSerializer dataSerializer = new JsonSerializer();
            IDataKeysStorage dataKeysStorage = new MapDataKeysStorage();

            string saveFolderPath = Application.isEditor ? Application.dataPath : Application.persistentDataPath;

            IDataRepository dataRepository = new LocalFileDataRepository(saveFolderPath, SaveFileExtension);

            return new SaveLoadService(dataSerializer, dataKeysStorage, dataRepository);
        }

        private static WalletService CreateWalletService(DIContainer container)
        {
            Dictionary<CurrencyTypes, ReactiveVariable<int>> currencies = new();

            foreach (CurrencyTypes currencyType in Enum.GetValues(typeof(CurrencyTypes)))
                currencies[currencyType] = new ReactiveVariable<int>();

            return new WalletService(currencies, container.Resolve<PlayerDataProvider>());
        }

        private static SceneSwitcherService CreateSceneSwitcherService(DIContainer container)
            => new SceneSwitcherService(
                container.Resolve<SceneLoaderService>(),
                container.Resolve<ILoadingScreen>(),
                container);

        private static SceneLoaderService CreateSceneLoaderService(DIContainer container)
            => new SceneLoaderService();

        private static ConfigsProviderService CreateConfigsProviderService(DIContainer container)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = container.Resolve<ResourcesAssetsLoader>();

            ResourcesConfigsLoader resourcesConfigsLoader = new ResourcesConfigsLoader(resourcesAssetsLoader);

            return new ConfigsProviderService(resourcesConfigsLoader);
        }

        private static ResourcesAssetsLoader CreateResourcesAssetsLoader(DIContainer container)
            => new ResourcesAssetsLoader();

        private static CoroutinesPerformer CreateCoroutinesPerformer(DIContainer container)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = container.Resolve<ResourcesAssetsLoader>();

            CoroutinesPerformer coroutinesPerformerPrefab = resourcesAssetsLoader
                .Load<CoroutinesPerformer>(CoroutinesPerformerPath);

            return Object.Instantiate(coroutinesPerformerPrefab);
        }

        private static StandardLoadingScreen CreateLoadingScreen(DIContainer container)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = container.Resolve<ResourcesAssetsLoader>();

            StandardLoadingScreen standardLoadingScreenPrefab = resourcesAssetsLoader
                .Load<StandardLoadingScreen>(StandardLoadingScreenPath);

            StandardLoadingScreen screen = Object.Instantiate(standardLoadingScreenPrefab);
            foreach (LocalizedLabels labels in screen.GetComponentsInChildren<LocalizedLabels>(true))
                labels.Initialize(container.Resolve<LocalizationService>());
            return screen;
        }
    }
}
