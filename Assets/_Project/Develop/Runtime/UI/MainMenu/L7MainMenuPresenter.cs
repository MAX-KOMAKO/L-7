using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.LevelSelect;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using Assets._Project.Develop.Runtime.Meta.Features.Purchases;
using System;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class L7MainMenuPresenter : IPresenter
    {
        private const float ExitClickDelay = 0.16f;
        private const float LevelClickDelay = 0.22f;

        private readonly L7MainMenuView _view;
        private readonly LevelSelectPresenter _levelSelect;
        private readonly IReadOnlyVariable<int> _gold;
        private readonly IReadOnlyVariable<int> _diamonds;
        private readonly PurchaseSaveCoordinator _purchaseCoordinator;
        private readonly PlayerStatsService _stats;
        private readonly SceneSwitcherService _sceneSwitcher;
        private readonly ICoroutinesPerformer _coroutines;
        private readonly MainMenuPopupService _popupService;

        private IDisposable _goldSubscription;
        private IDisposable _diamondsSubscription;
        private IDisposable _purchaseSubscription;
        private IDisposable _winsSubscription;
        private IDisposable _defeatsSubscription;
        private Coroutine _exitProcess;
        private Coroutine _levelStartProcess;

        private bool _isStarting;
        private bool _isExiting;
        private bool _isPopupOpen;
        private bool _isLevelSelectOpen;
        private bool _isDisposed;
        private bool _exitConfirmed;

        public L7MainMenuPresenter(L7MainMenuView view, LevelSelectPresenter levelSelect, WalletService wallet,
            PlayerStatsService stats, SceneSwitcherService sceneSwitcher, ICoroutinesPerformer coroutines,
            MainMenuPopupService popupService, PurchaseSaveCoordinator purchaseCoordinator)
        {
            _view = view;
            _levelSelect = levelSelect;
            _gold = wallet.GetCurrency(CurrencyTypes.Gold);
            _diamonds = wallet.GetCurrency(CurrencyTypes.Diamond);
            _purchaseCoordinator = purchaseCoordinator;
            _stats = stats;
            _sceneSwitcher = sceneSwitcher;
            _coroutines = coroutines;
            _popupService = popupService;
        }

        private string SavingMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.ProfileSaving);
        private string PurchasingMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.PurchaseInProgress);
        private string ExitConfirmationMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.UnsavedExitConfirmation);
        private string SaveFailedMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.SaveFailedOpenEitherShopToRetry);

        public void Initialize()
        {
            _view.ValidateUpgradeReferences();
            _levelSelect.Initialize();

            _levelSelect.BackRequested += OnLevelSelectBack;
            _levelSelect.LevelSelected += OnLevelSelected;

            _view.SetExitOverlayVisible(false);

            _diamondsSubscription = _diamonds.Subscribe((_, value) => _view.ShowDiamonds(value));
            _purchaseSubscription = _purchaseCoordinator.Changed.Subscribe(OnPurchaseChanged);
            _goldSubscription = _gold.Subscribe((_, value) => _view.ShowGold(value));
            _winsSubscription = _stats.WinsCount.Subscribe((_, value) => _view.ShowWins(value));
            _defeatsSubscription = _stats.DefeatsCount.Subscribe((_, value) => _view.ShowDefeats(value));

            _view.PlayRequested += OnPlayRequested;
            _view.HowToPlayRequested += OnHowToPlayRequested;
            _view.ExitRequested += OnExitRequested;
            _view.UpgradesRequested += OnUpgradesRequested;
            _view.DiamondShopRequested += OnDiamondShopRequested;
            _view.SettingsRequested += OnSettingsRequested;

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            _view.ShowDiamonds(_diamonds.Value);
            _view.ShowGold(_gold.Value);
            _view.ShowWins(_stats.WinsCount.Value);
            _view.ShowDefeats(_stats.DefeatsCount.Value);
            UpdateButtons();
        }

        public void Dispose()
        {
            _isDisposed = true;

            _levelSelect.BackRequested -= OnLevelSelectBack;
            _levelSelect.LevelSelected -= OnLevelSelected;

            _levelSelect.Dispose();

            if (_exitProcess != null)
            {
                _coroutines.StopPerform(_exitProcess);
                _exitProcess = null;
            }

            if (_levelStartProcess != null)
            {
                _coroutines.StopPerform(_levelStartProcess);
                _levelStartProcess = null;
            }

            _view.PlayRequested -= OnPlayRequested;
            _view.HowToPlayRequested -= OnHowToPlayRequested;
            _view.ExitRequested -= OnExitRequested;
            _view.UpgradesRequested -= OnUpgradesRequested;
            _view.DiamondShopRequested -= OnDiamondShopRequested;
            _view.SettingsRequested -= OnSettingsRequested;

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;

            _diamondsSubscription?.Dispose();
            _purchaseSubscription?.Dispose();
            _goldSubscription?.Dispose();
            _winsSubscription?.Dispose();
            _defeatsSubscription?.Dispose();
        }

        private void OnPurchaseChanged()
        {
            _exitConfirmed = false;
            UpdateButtons();
        }

        private void OnUpgradesRequested()
        {
            if (_isStarting || _isExiting || _isPopupOpen || _isLevelSelectOpen || _isDisposed)
                return;

            _exitConfirmed = false;
            _isPopupOpen = true;
            UpdateButtons();

            try
            {
                _popupService.OpenPermanentUpgradesPopup(OnPopupClosed);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                OnPopupClosed();
            }
        }

        private void OnDiamondShopRequested()
        {
            if (_isStarting || _isExiting || _isPopupOpen || _isLevelSelectOpen || _isDisposed)
                return;

            _exitConfirmed = false;
            _isPopupOpen = true;
            UpdateButtons();

            try
            {
                _popupService.OpenDiamondShopPopup(OnPopupClosed);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                OnPopupClosed();
            }
        }

        private void OnHowToPlayRequested()
        {
            if (_isStarting || _isExiting || _isPopupOpen || _isLevelSelectOpen || _isDisposed)
                return;

            _exitConfirmed = false;
            _isPopupOpen = true;
            UpdateButtons();

            try
            {
                _popupService.OpenHowToPlayPopup(OnPopupClosed);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                OnPopupClosed();
            }
        }

        private void OnLanguageChanged()
        {
            if (_isDisposed) return;
            _view.ShowGold(_gold.Value);
            _view.ShowDiamonds(_diamonds.Value);
            _view.ShowWins(_stats.WinsCount.Value);
            _view.ShowDefeats(_stats.DefeatsCount.Value);
            UpdateButtons();
        }

        private void OnSettingsRequested()
        {
            if (_isStarting || _isExiting || _isPopupOpen || _isLevelSelectOpen || _isDisposed) return;
            _exitConfirmed = false;
            _isPopupOpen = true;
            UpdateButtons();

            try { _popupService.OpenSettingsPopup(OnPopupClosed); }
            catch (Exception exception) { Debug.LogException(exception); OnPopupClosed(); }
        }

        private void OnPopupClosed()
        {
            _isPopupOpen = false;

            if (_isDisposed == false)
                UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool enabled = _isStarting == false && _isExiting == false && _isPopupOpen == false && _isLevelSelectOpen == false && _isDisposed == false;
            _view.SetPlayEnabled(enabled && _purchaseCoordinator.CanStartRun);
            _view.SetHowToPlayEnabled(enabled);
            _view.SetUpgradesEnabled(enabled);
            _view.SetDiamondShopEnabled(enabled);
            _view.SetSettingsEnabled(enabled);
            _view.SetExitEnabled(enabled && _purchaseCoordinator.IsBusy == false);
            _view.ShowSaveWarning(_purchaseCoordinator.IsSaving ? SavingMessage : _purchaseCoordinator.IsBusy
                ? PurchasingMessage : _purchaseCoordinator.HasPendingSave
                ? (_exitConfirmed ? ExitConfirmationMessage : SaveFailedMessage) : string.Empty);
        }

        private void OnExitRequested()
        {
            if (_isStarting || _isExiting || _isPopupOpen || _isLevelSelectOpen || _isDisposed)
            {
                return;
            }

            if (_purchaseCoordinator.IsBusy)
                return;

            if (_purchaseCoordinator.HasPendingSave && _exitConfirmed == false)
            {
                _exitConfirmed = true;
                UpdateButtons();

                return;
            }

            _isExiting = true;
            UpdateButtons();
            _view.SetExitOverlayVisible(true);
            _exitProcess = _coroutines.StartPerform(QuitAfterClick());
        }

        private IEnumerator QuitAfterClick()
        {
            yield return new WaitForSecondsRealtime(ExitClickDelay);
            _exitProcess = null;

            if (_isDisposed == false)
                Application.Quit();
        }

        private void OnPlayRequested() => OpenLevelSelection();

        public void OpenLevelSelection()
        {
            if (_isStarting || _isExiting || _isPopupOpen || _isLevelSelectOpen || _isDisposed || _purchaseCoordinator.CanStartRun == false)
                return;

            _isLevelSelectOpen = true;
            _exitConfirmed = false;
            UpdateButtons();

            try
            {
                _view.gameObject.SetActive(false);
                _levelSelect.Show();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                OnLevelSelectBack();
            }
        }

        private void OnLevelSelectBack()
        {
            if (_isDisposed || _isStarting || _isLevelSelectOpen == false)
                return;

            _levelSelect.Hide();
            _isLevelSelectOpen = false;
            _view.gameObject.SetActive(true);
            UpdateButtons();
        }

        private void OnLevelSelected(LevelConfig level)
        {
            if (_isStarting || _isDisposed || _isLevelSelectOpen == false || _purchaseCoordinator.CanStartRun == false)
                return;

            try
            {
                var arguments = new GameplayInputArgs(level);
                _isStarting = true;
                _levelStartProcess = _coroutines.StartPerform(StartLevelAfterClick(arguments));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                _isStarting = false;
                _levelSelect.Show();
            }
        }

        private IEnumerator StartLevelAfterClick(GameplayInputArgs arguments)
        {
            yield return new WaitForSecondsRealtime(LevelClickDelay);
            _levelStartProcess = null;

            if (_isDisposed)
                yield break;

            if (_purchaseCoordinator.CanStartRun == false)
            {
                _isStarting = false;
                _levelSelect.Show();

                yield break;
            }

            _levelSelect.Hide();
            yield return _sceneSwitcher.ProcessSwitchTo(Scenes.L7Gameplay, arguments);
        }

        private void OnSelectedLocaleChanged(Locale _) => OnLanguageChanged();
    }
}
