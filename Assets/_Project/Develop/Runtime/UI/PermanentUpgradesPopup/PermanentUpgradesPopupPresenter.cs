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
        private readonly LocalizationService _localization;
        private readonly PurchaseSaveCoordinator _purchaseCoordinator;
        private readonly IReadOnlyVariable<int> _diamonds;
        private readonly PermanentUpgradePresenter[] _cards;
        private IDisposable _purchaseSubscription;
        private IDisposable _balanceSubscription;
        private bool _canInteract;

        public PermanentUpgradesPopupPresenter(PermanentUpgradesPopupView view, PurchaseSaveCoordinator purchaseCoordinator,
            WalletService wallet, ICoroutinesPerformer coroutines, PermanentUpgradePresenter[] cards, LocalizationService localization) : base(coroutines)
        {
            _view = view;
            _localization = localization;
            _purchaseCoordinator = purchaseCoordinator;
            _diamonds = wallet.GetCurrency(CurrencyTypes.Diamond);
            _cards = cards;
        }

        protected override PopupViewBase PopupView => _view;

        private string SavingMessage => _localization.Text("Сохранение…", "Saving…");
        private string PurchasingMessage => _localization.Text("Выполняется покупка…", "Purchase in progress…");
        private string SaveFailedMessage => _localization.Text("Не удалось сохранить. Повторите сохранение изменений.", "Save failed. Retry saving changes.");

        public override void Initialize()
        {
            base.Initialize();
            foreach (PermanentUpgradePresenter card in _cards)
                card.Initialize();

            _view.RetryRequested += OnRetryRequested;
            _purchaseSubscription = _purchaseCoordinator.Changed.Subscribe(Refresh);
            _balanceSubscription = _diamonds.Subscribe((_, _) => Refresh());
            Refresh();
        }

        public override void Dispose()
        {
            _canInteract = false;
            _view.RetryRequested -= OnRetryRequested;
            _purchaseSubscription?.Dispose();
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
    }
}
