using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagment;
using Assets._Project.Develop.Runtime.UI.MainMenu.HowToPlayPopup;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;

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
                .Load<LevelsListConfig>("Configs/Gameplay/Levels/L7LevelsListConfig");
            return new L7MainMenuPresenter(view, catalog, _container.Resolve<WalletService>(),
                _container.Resolve<PlayerStatsService>(), _container.Resolve<SceneSwitcherService>(),
                _container.Resolve<ICoroutinesPerformer>(), _container.Resolve<MainMenuPopupService>());
        }

        public HowToPlayPopupPresenter CreateHowToPlayPopup(HowToPlayPopupView view)
        {
            return new HowToPlayPopupPresenter(view, _container.Resolve<ICoroutinesPerformer>());
        }

        public MainMenuScreenPresenter CreateMainMenuScreen(MainMenuScreenView view)
        {
            return new MainMenuScreenPresenter(
                view,
                _container.Resolve<ProjectPresentersFactory>(),
                _container.Resolve<MainMenuPopupService>());
        }
    }
}
