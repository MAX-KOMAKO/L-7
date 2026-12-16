using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.UI;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.MainMenu;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagment;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Meta.Infrastructure
{
    public class MainMenuContextRegistrations
    {
        private const string MainMenuUIRootPath = "UI/MainMenu/MainMenuUIRoot";

        public static void Process(DIContainer container, bool useLegacyMenu)
        {
            container.RegisterAsSingle(CreateMainMenuUIRoot).NonLazy();
            container.RegisterAsSingle(CreateMainMenuPresentersFactory);

            if (useLegacyMenu)
            {
                container.RegisterAsSingle(CreateMainMenuScreenPresenter).NonLazy();
                container.RegisterAsSingle(CreateMainMenuPopupService);
            }
            else
            {
                container.RegisterAsSingle(CreateL7MainMenuPopupService);
                container.RegisterAsSingle(CreateL7MainMenuPresenter).NonLazy();
            }
        }

        private static L7MainMenuPresenter CreateL7MainMenuPresenter(DIContainer container)
        {
            var root = container.Resolve<MainMenuUIRoot>();
            var view = container.Resolve<ViewsFactory>().Create<L7MainMenuView>(ViewIDs.L7MainMenuScreen, root.HUDLayer);
            IAudioPlayer audioPlayer = container.Resolve<IAudioPlayer>();

            foreach (AudioButtonClick button in view.GetComponentsInChildren<AudioButtonClick>(true))
                button.Initialize(audioPlayer);

            return container.Resolve<MainMenuPresentersFactory>().CreateL7MainMenu(view);
        }

        private static MainMenuPopupService CreateMainMenuPopupService(DIContainer container)
        {
            return new MainMenuPopupService(
                container.Resolve<ViewsFactory>(),
                container.Resolve<ProjectPresentersFactory>(),
                container.Resolve<MainMenuUIRoot>());
        }

        private static MainMenuPopupService CreateL7MainMenuPopupService(DIContainer container)
        {
            return new MainMenuPopupService(
                container.Resolve<ViewsFactory>(),
                container.Resolve<ProjectPresentersFactory>(),
                container.Resolve<MainMenuUIRoot>(),
                container.Resolve<MainMenuPresentersFactory>(),
                container.Resolve<IAudioPlayer>());
        }

        private static MainMenuUIRoot CreateMainMenuUIRoot(DIContainer container)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = container.Resolve<ResourcesAssetsLoader>();

            MainMenuUIRoot mainMenuUIRootPrefab = resourcesAssetsLoader
                .Load<MainMenuUIRoot>(MainMenuUIRootPath);

            return Object.Instantiate(mainMenuUIRootPrefab);
        }

        private static MainMenuPresentersFactory CreateMainMenuPresentersFactory(DIContainer container)
        {
            return new MainMenuPresentersFactory(container);
        }

        private static MainMenuScreenPresenter CreateMainMenuScreenPresenter(DIContainer container)
        {
            MainMenuUIRoot uiRoot = container.Resolve<MainMenuUIRoot>();

            MainMenuScreenView view = container
                .Resolve<ViewsFactory>()
                .Create<MainMenuScreenView>(ViewIDs.MainMenuScreen, uiRoot.HUDLayer);

            MainMenuScreenPresenter presenter = container
                .Resolve<MainMenuPresentersFactory>()
                .CreateMainMenuScreen(view);

            return presenter;
        }
    }
}
