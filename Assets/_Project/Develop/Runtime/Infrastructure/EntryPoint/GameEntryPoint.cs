using Assets._Project.Develop.Runtime.Utilities.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Meta.Features.Purchases;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagment;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.LoadingScreen;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Infrastructure.EntryPoint
{
    public class GameEntryPoint : MonoBehaviour
    {
        private const int TargetFrameRate = 60;
        private const float InitializationDelay = 1f;

        private void Awake()
        {
            Debug.Log("Старт проекта, сетап настроек");

            SetupAppSettings();

            Debug.Log("Процесс регистрации сервисов всего проекта");

            DIContainer projectContainer = new DIContainer();

            ProjectContextRegistrations.Process(projectContainer);

            projectContainer.Initialize();

            projectContainer.Resolve<ICoroutinesPerformer>().StartPerform(Initialize(projectContainer));
        }

        private void SetupAppSettings()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = TargetFrameRate;
        }

        private IEnumerator Initialize(DIContainer container)
        {
            ILoadingScreen loadingScreen = container.Resolve<ILoadingScreen>();
            SceneSwitcherService sceneSwitcherService = container.Resolve<SceneSwitcherService>();
            PlayerDataProvider playerDataProvider = container.Resolve<PlayerDataProvider>();

            var initialization = LocalizationSettings.InitializationOperation;
            yield return initialization;

            if (initialization.Status != AsyncOperationStatus.Succeeded)
                throw new System.InvalidOperationException("Unity Localization initialization failed.");

            GamePreferences preferences = container.Resolve<GamePreferences>();
            Locale locale = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier(preferences.Current.English ? "en" : "ru"));

            if (locale == null)
                throw new System.InvalidOperationException("The saved L7 locale is not registered.");

            if (LocalizationSettings.SelectedLocale != locale)
            {
                LocalizationSettings.SelectedLocale = locale;
                initialization = LocalizationSettings.InitializationOperation;
                yield return initialization;

                if (initialization.Status != AsyncOperationStatus.Succeeded)
                    throw new System.InvalidOperationException("L7 locale initialization failed.");
            }

            loadingScreen.Show();

            Debug.Log("Начинается инициализация сервисов");

            yield return container.Resolve<ConfigsProviderService>().LoadAsync();

            bool isPlayerDataSaveExists = false;

            yield return playerDataProvider.ExistsAsync(result => isPlayerDataSaveExists = result);

            if (isPlayerDataSaveExists)
                yield return playerDataProvider.LoadAsync();
            else
                playerDataProvider.Reset();

            PermanentUpgradesService upgrades = container.Resolve<PermanentUpgradesService>();
            PurchaseSaveCoordinator coordinator = container.Resolve<PurchaseSaveCoordinator>();

            upgrades.SaveMigration();

            while (coordinator.IsBusy)
                yield return null;

            yield return new WaitForSeconds(InitializationDelay);

            Debug.Log("Завершается инициализация сервисов");

            loadingScreen.Hide();

            yield return sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu);
        }
    }
}
