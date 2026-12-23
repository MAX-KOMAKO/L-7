using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;

namespace Assets._Project.Develop.Runtime.UI.MainMenu.HowToPlayPopup
{
    public class HowToPlayPopupPresenter : PopupPresenterBase
    {
        private readonly HowToPlayPopupView _view;

        public HowToPlayPopupPresenter(HowToPlayPopupView view, ICoroutinesPerformer coroutinesPerformer)
            : base(coroutinesPerformer)
        {
            _view = view;
        }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            Render();
        }

        public override void Dispose()
        {
            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;

            base.Dispose();
        }

        private void Render() => _view.SetText(LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.HowToPlayInstructions));

        private void OnSelectedLocaleChanged(Locale _) => Render();
    }
}
