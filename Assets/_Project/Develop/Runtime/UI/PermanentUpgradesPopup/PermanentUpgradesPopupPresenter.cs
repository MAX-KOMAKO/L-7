using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Meta.Features.Purchases;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.UI.PermanentUpgradesPopup
{
    public class PermanentUpgradesPopupPresenter : PopupPresenterBase
    {
        private readonly PermanentUpgradesPopupView _view;
        private readonly PurchaseSaveCoordinator _purchaseCoordinator;
        private readonly IReadOnlyVariable<int> _diamonds;
        private readonly PermanentUpgradePresenter[] _cards;

        private IDisposable _purchaseSubscription;
        private IDisposable _balanceSubscription;
        private bool _canInteract;

        public PermanentUpgradesPopupPresenter(PermanentUpgradesPopupView view, PurchaseSaveCoordinator purchaseCoordinator,
            WalletService wallet, ICoroutinesPerformer coroutines, PermanentUpgradePresenter[] cards) : base(coroutines)
        {
            _view = view;
            _purchaseCoordinator = purchaseCoordinator;
            _diamonds = wallet.GetCurrency(CurrencyTypes.Diamond);
            _cards = cards;
        }

        protected override PopupViewBase PopupView => _view;

        private string SavingMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.ProfileSaving);
        private string PurchasingMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.PurchaseInProgress);
        private string SaveFailedMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.SaveFailedRetrySavingChanges);

        public override void Initialize()
        {
            base.Initialize();

            foreach (PermanentUpgradePresenter card in _cards)
                card.Initialize();

            _view.RetryRequested += OnRetryRequested;

            _purchaseSubscription = _purchaseCoordinator.Changed.Subscribe(Refresh);

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            _balanceSubscription = _diamonds.Subscribe((_, _) => Refresh());

            Refresh();
        }

        public override void Dispose()
        {
            _canInteract = false;

            _view.RetryRequested -= OnRetryRequested;

            _purchaseSubscription?.Dispose();

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;

            _balanceSubscription?.Dispose();

            foreach (PermanentUpgradePresenter card in _cards)
                card.Dispose();

            base.Dispose();
        }

        protected override void OnPostShow()
        {
            base.OnPostShow();
            _canInteract = true;
            Refresh();
        }

        protected override void OnPreHide()
        {
            _canInteract = false;
            Refresh();
            base.OnPreHide();
        }

        private void Refresh()
        {
            _view.ShowDiamonds(_diamonds.Value);
            _view.ShowSaveStatus(_purchaseCoordinator.IsSaving ? SavingMessage : _purchaseCoordinator.IsBusy
                ? PurchasingMessage : _purchaseCoordinator.HasPendingSave ? SaveFailedMessage : string.Empty);
            bool canRetry = _purchaseCoordinator.HasPendingSave && _purchaseCoordinator.IsBusy == false;
            _view.SetRetryVisible(canRetry);
            _view.SetRetryEnabled(_canInteract && canRetry);

            foreach (PermanentUpgradePresenter card in _cards)
                card.SetInteractionEnabled(_canInteract);
        }

        private void OnRetryRequested()
        {
            if (_canInteract)
                _purchaseCoordinator.TryRetrySave();
        }

        private void OnSelectedLocaleChanged(Locale _) => Refresh();
    }
}
