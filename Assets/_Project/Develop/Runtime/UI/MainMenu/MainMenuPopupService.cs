using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.MainMenu.HowToPlayPopup;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class MainMenuPopupService : PopupService
    {
        private readonly MainMenuUIRoot _uiRoot;
        private readonly MainMenuPresentersFactory _mainMenuPresentersFactory;
        private readonly IAudioPlayer _audioPlayer;

        public MainMenuPopupService(
            ViewsFactory viewsFactory,
            ProjectPresentersFactory presentersFactory,
            MainMenuUIRoot uiRoot)
            : base(viewsFactory, presentersFactory)
        {
            _uiRoot = uiRoot;
        }

        public MainMenuPopupService(
            ViewsFactory viewsFactory,
            ProjectPresentersFactory presentersFactory,
            MainMenuUIRoot uiRoot,
            MainMenuPresentersFactory mainMenuPresentersFactory,
            IAudioPlayer audioPlayer)
            : this(viewsFactory, presentersFactory, uiRoot)
        {
            _mainMenuPresentersFactory = mainMenuPresentersFactory;
            _audioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));
        }

        protected override Transform PopupLayer => _uiRoot.PopupsLayer;

        public HowToPlayPopupPresenter OpenHowToPlayPopup(Action closedCallback)
        {
            if (_mainMenuPresentersFactory == null)
                throw new InvalidOperationException("How to play popup is not configured in this menu.");

            HowToPlayPopupView view = ViewsFactory.Create<HowToPlayPopupView>(ViewIDs.HowToPlayPopup, PopupLayer);
            HowToPlayPopupPresenter popup;

            try
            {
                view.ValidateReferences();

                foreach (AudioButtonClick button in view.GetComponentsInChildren<AudioButtonClick>(true))
                    button.Initialize(_audioPlayer);

                popup = _mainMenuPresentersFactory.CreateHowToPlayPopup(view);
            }
            catch
            {
                ViewsFactory.Release(view);
                throw;
            }

            OnPopupCreated(popup, view, closedCallback);
            return popup;
        }
    }
}
