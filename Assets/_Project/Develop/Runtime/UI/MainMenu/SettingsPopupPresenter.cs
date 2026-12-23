using UnityEngine.Localization.Settings;
using UnityEngine;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.Settings;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public sealed class SettingsPopupPresenter : PopupPresenterBase
    {
        private readonly SettingsPopupView _view;
        private readonly GamePreferences _preferences;

        private bool _canSave;
        private bool _bound;

        public SettingsPopupPresenter(SettingsPopupView view, GamePreferences preferences, ICoroutinesPerformer coroutines) : base(coroutines)
        {
            _view = view;
            _preferences = preferences;
        }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();
            _view.ValidateReferences();
            _view.Render(_preferences.Current);
            _view.SetAudioOptionsEnabled(_preferences.Current.Master);
            _view.ShowError(string.Empty);
            _view.SetSaveEnabled(false);

            _view.Bind();
            _bound = true;

            _view.SaveRequested += OnSave;
            _view.Changed += OnChanged;
        }

        protected override void OnPostShow()
        {
            base.OnPostShow();

            _canSave = true;
            _view.SetSaveEnabled(true);
        }

        protected override void OnPreHide()
        {
            _canSave = false;
            _view.SetSaveEnabled(false);
            base.OnPreHide();
        }

        public override void Dispose()
        {
            _canSave = false;

            if (_bound)
            {
                _view.SaveRequested -= OnSave;
                _view.Changed -= OnChanged;
                _view.Unbind();
                _bound = false;
            }

            base.Dispose();
        }

        private void OnChanged()
        {
            _view.SetAudioOptionsEnabled(_view.Draft.Master);
            _view.ShowError(string.Empty);
        }

        private void OnSave()
        {
            if (_canSave == false) return;

            _canSave = false;
            _view.SetSaveEnabled(false);

            Preferences draft = _view.Draft;
            Locale locale = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier(draft.English ? "en" : "ru"));

            if (locale == null)
                Debug.LogError("The selected L7 locale is not registered.");

            if (locale != null && _preferences.TrySave(draft))
            {
                if (LocalizationSettings.SelectedLocale != locale)
                    LocalizationSettings.SelectedLocale = locale;

                OnCloseRequest();

                return;
            }

            _view.ShowError(LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.CouldNotSaveSettingsPleaseRetry));

            _canSave = true;
            _view.SetSaveEnabled(true);
        }
    }
}
