using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagment;
using Assets._Project.Develop.Runtime.UI.MainMenu.HowToPlayPopup;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.UI.PermanentUpgradesPopup;
using Assets._Project.Develop.Runtime.UI.DiamondShopPopup;
using Assets._Project.Develop.Runtime.Meta.Features.DiamondShop;
using Assets._Project.Develop.Runtime.Meta.Features.Purchases;
using Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.LevelSelect;
using Assets._Project.Develop.Runtime.Utilities.Audio;
using System;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class MainMenuPresentersFactory
    {
        private readonly DIContainer _container;

        public MainMenuPresentersFactory(DIContainer container)
        {
            _container = container;
        }

        public L7MainMenuPresenter CreateL7MainMenu(L7MainMenuView view)
        {
            var catalog = _container.Resolve<ResourcesAssetsLoader>()
                .Load<LevelsListConfig>(LevelsListConfig.CampaignCatalogPath);
            if (catalog == null)
                throw new InvalidOperationException("Missing L11 campaign catalog.");

            catalog.ValidateForCampaign();
            var views = _container.Resolve<ViewsFactory>();
            var root = _container.Resolve<MainMenuUIRoot>();
            var selectorView = views.Create<LevelSelectView>(ViewIDs.LevelSelect, root.HUDLayer);
            selectorView.SetVisible(false);

            try
            {
                var audioPlayer = _container.Resolve<IAudioPlayer>();

                foreach (AudioButtonClick button in selectorView.GetComponentsInChildren<AudioButtonClick>(true))
                    button.Initialize(audioPlayer);

                var wallet = _container.Resolve<WalletService>();
                var purchases = _container.Resolve<PurchaseSaveCoordinator>();
                var selector = new LevelSelectPresenter(selectorView, views, catalog,
                    _container.Resolve<LevelsProgressionService>(), purchases, wallet, audioPlayer, _container.Resolve<LocalizationService>());

                return new L7MainMenuPresenter(view, selector, wallet, _container.Resolve<PlayerStatsService>(),
                    _container.Resolve<SceneSwitcherService>(), _container.Resolve<ICoroutinesPerformer>(),
                    _container.Resolve<MainMenuPopupService>(), purchases, _container.Resolve<LocalizationService>());
            }
            catch
            {
                views.Release(selectorView);
                throw;
            }
        }

        public PermanentUpgradesPopupPresenter CreatePermanentUpgradesPopup(PermanentUpgradesPopupView view)
        {
            PermanentUpgradesService upgrades = _container.Resolve<PermanentUpgradesService>();
            PermanentUpgradePresenter[] cards =
            {
                new PermanentUpgradePresenter(view.WaveHeal, PermanentUpgradeType.WaveHeal, upgrades, _container.Resolve<LocalizationService>()),
                new PermanentUpgradePresenter(view.FirstEnemiesDamage, PermanentUpgradeType.FirstEnemiesDamage, upgrades, _container.Resolve<LocalizationService>()),
                new PermanentUpgradePresenter(view.ClickDamage, PermanentUpgradeType.ClickDamage, upgrades, _container.Resolve<LocalizationService>())
            };
            return new PermanentUpgradesPopupPresenter(view, _container.Resolve<PurchaseSaveCoordinator>(), _container.Resolve<WalletService>(),
                _container.Resolve<ICoroutinesPerformer>(), cards, _container.Resolve<LocalizationService>());
        }

        public DiamondShopPopupPresenter CreateDiamondShopPopup(DiamondShopPopupView view)
        {
            return new DiamondShopPopupPresenter(view, _container.Resolve<DiamondShopService>(),
                _container.Resolve<PurchaseSaveCoordinator>(), _container.Resolve<WalletService>(),
                _container.Resolve<ICoroutinesPerformer>(), _container.Resolve<LocalizationService>());
        }

        public HowToPlayPopupPresenter CreateHowToPlayPopup(HowToPlayPopupView view)
        {
            return new HowToPlayPopupPresenter(view, _container.Resolve<ICoroutinesPerformer>(), _container.Resolve<LocalizationService>());
        }

        public SettingsPopupPresenter CreateSettingsPopup(SettingsPopupView view)
            => new SettingsPopupPresenter(view, _container.Resolve<GamePreferences>(), _container.Resolve<LocalizationService>(), _container.Resolve<ICoroutinesPerformer>());

        public MainMenuScreenPresenter CreateMainMenuScreen(MainMenuScreenView view)
        {
            return new MainMenuScreenPresenter(
                view,
                _container.Resolve<ProjectPresentersFactory>(),
                _container.Resolve<MainMenuPopupService>());
        }
    }
}
