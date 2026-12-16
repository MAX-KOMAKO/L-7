using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.MainMenu.HowToPlayPopup;
using Assets._Project.Develop.Runtime.UI.PermanentUpgradesPopup;
using Assets._Project.Develop.Runtime.UI.DiamondShopPopup;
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

        public PermanentUpgradesPopupPresenter OpenPermanentUpgradesPopup(Action closedCallback)
        {
            if (_mainMenuPresentersFactory == null)
                throw new InvalidOperationException("Permanent upgrades popup is not configured in this menu.");

            PermanentUpgradesPopupView view = ViewsFactory.Create<PermanentUpgradesPopupView>(ViewIDs.PermanentUpgradesPopup, PopupLayer);
            PermanentUpgradesPopupPresenter popup;

            try
            {
                view.ValidateReferences();
                foreach (AudioButtonClick button in view.GetComponentsInChildren<AudioButtonClick>(true))
                    button.Initialize(_audioPlayer);

                popup = _mainMenuPresentersFactory.CreatePermanentUpgradesPopup(view);
            }
            catch
            {
                ViewsFactory.Release(view);
                throw;
            }

            OnPopupCreated(popup, view, closedCallback);
            return popup;
        }

        public DiamondShopPopupPresenter OpenDiamondShopPopup(Action closedCallback)
        {
            if (_mainMenuPresentersFactory == null)
                throw new InvalidOperationException("Diamond shop popup is not configured in this menu.");

            DiamondShopPopupView view = ViewsFactory.Create<DiamondShopPopupView>(ViewIDs.DiamondShopPopup, PopupLayer);
            DiamondShopPopupPresenter popup;

            try
            {
                view.ValidateReferences();
                foreach (AudioButtonClick button in view.GetComponentsInChildren<AudioButtonClick>(true))
                    button.Initialize(_audioPlayer);

                popup = _mainMenuPresentersFactory.CreateDiamondShopPopup(view);
            }
            catch
            {
                ViewsFactory.Release(view);
                throw;
            }

            OnPopupCreated(popup, view, closedCallback);
            return popup;
        }

        public SettingsPopupPresenter OpenSettingsPopup(Action closedCallback)
        {
            if (_mainMenuPresentersFactory == null)
                throw new InvalidOperationException("Settings popup is not configured in this menu.");
            SettingsPopupView view = ViewsFactory.Create<SettingsPopupView>(ViewIDs.SettingsPopup, PopupLayer);
            SettingsPopupPresenter popup;
            try
            {
                view.ValidateReferences();
                foreach (AudioButtonClick button in view.GetComponentsInChildren<AudioButtonClick>(true))
                    button.Initialize(_audioPlayer);
                popup = _mainMenuPresentersFactory.CreateSettingsPopup(view);
            }
            catch
            {
                ViewsFactory.Release(view);
                throw;
            }
            OnPopupCreated(popup, view, closedCallback);
            return popup;
        }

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
