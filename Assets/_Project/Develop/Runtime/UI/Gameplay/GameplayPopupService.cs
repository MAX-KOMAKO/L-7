using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayPopupService : PopupService
    {
        private readonly GameplayPresentersFactory _factory;
        private readonly Transform _layer;

        private bool _resultOpened;

        public GameplayPopupService(ViewsFactory viewsFactory, ProjectPresentersFactory presentersFactory,
            GameplayPresentersFactory factory, Transform layer) : base(viewsFactory, presentersFactory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
            _layer = layer != null ? layer : throw new ArgumentNullException(nameof(layer));
        }

        protected override Transform PopupLayer => _layer;

        public void OpenResultPopup()
        {
            if (_resultOpened)
                return;

            GameplayResultPopupView view = ViewsFactory.Create<GameplayResultPopupView>(ViewIDs.GameplayResultPopup, PopupLayer);
            GameplayResultPopupPresenter presenter;

            try
            {
                presenter = _factory.CreateResultPopup(view);
            }
            catch
            {
                ViewsFactory.Release(view);

                throw;
            }

            OnPopupCreated(presenter, view);
            _resultOpened = true;
        }
    }
}
