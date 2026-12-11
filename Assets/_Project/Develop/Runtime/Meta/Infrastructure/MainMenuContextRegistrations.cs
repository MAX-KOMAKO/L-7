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

        private static MainMenuPopupService CreateMainMenuPopupService(DIContainer c)
        {
            return new MainMenuPopupService(
                c.Resolve<ViewsFactory>(),
                c.Resolve<ProjectPresentersFactory>(),
                c.Resolve<MainMenuUIRoot>());
        }

        private static MainMenuPopupService CreateL7MainMenuPopupService(DIContainer c)
        {
            return new MainMenuPopupService(
                c.Resolve<ViewsFactory>(),
                c.Resolve<ProjectPresentersFactory>(),
                c.Resolve<MainMenuUIRoot>(),
                c.Resolve<MainMenuPresentersFactory>(),
                c.Resolve<IAudioPlayer>());
        }

        private static MainMenuUIRoot CreateMainMenuUIRoot(DIContainer c)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = c.Resolve<ResourcesAssetsLoader>();

            MainMenuUIRoot mainMenuUIRootPrefab = resourcesAssetsLoader
                .Load<MainMenuUIRoot>("UI/MainMenu/MainMenuUIRoot");

            return Object.Instantiate(mainMenuUIRootPrefab);
        }

        private static MainMenuPresentersFactory CreateMainMenuPresentersFactory(DIContainer c)
        {
            return new MainMenuPresentersFactory(c);
        }

        private static MainMenuScreenPresenter CreateMainMenuScreenPresenter(DIContainer c)
        {
            MainMenuUIRoot uiRoot = c.Resolve<MainMenuUIRoot>();

            MainMenuScreenView view = c
                .Resolve<ViewsFactory>()
                .Create<MainMenuScreenView>(ViewIDs.MainMenuScreen, uiRoot.HUDLayer);

            MainMenuScreenPresenter presenter = c
                .Resolve<MainMenuPresentersFactory>()
                .CreateMainMenuScreen(view);

            return presenter;
        }
    }
}
