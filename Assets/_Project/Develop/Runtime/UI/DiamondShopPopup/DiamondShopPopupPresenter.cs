using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Configs.Meta.DiamondShop;
using Assets._Project.Develop.Runtime.Meta.Features.DiamondShop;
using Assets._Project.Develop.Runtime.Meta.Features.Purchases;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.UI.DiamondShopPopup
{
    public class DiamondShopPopupPresenter : PopupPresenterBase
    {
        private const string PriceFormat = "{0} ₽";

        private readonly DiamondShopPopupView _view;
        private readonly DiamondShopService _shop;
        private readonly PurchaseSaveCoordinator _purchaseCoordinator;
        private readonly IReadOnlyVariable<int> _diamonds;

        private IDisposable _purchaseSubscription;
        private IDisposable _balanceSubscription;
        private bool _canInteract;

        public DiamondShopPopupPresenter(DiamondShopPopupView view, DiamondShopService shop,
            PurchaseSaveCoordinator purchaseCoordinator, WalletService wallet, ICoroutinesPerformer coroutines) : base(coroutines)
        {
            _view = view;
            _shop = shop;
            _purchaseCoordinator = purchaseCoordinator;
            _diamonds = wallet.GetCurrency(CurrencyTypes.Diamond);
        }

        protected override PopupViewBase PopupView => _view;

        private string PendingPrice => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Payment);
        private string SavingMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.ShopSaving);
        private string PurchasingMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.SimulatedPayment);
        private string SaveFailedMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.SaveFailedRetrySaving);
        private string DeclinedMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.SimulatedPaymentDeclined);
        private string BalanceLimitMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.BalanceLimitReached);
        private string DuplicateMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.PurchaseAlreadyProcessed);
        private string FailedMessage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.PurchaseFailed);

        public override void Initialize()
        {
            base.Initialize();

            if (_view.Offers.Count != _shop.Offers.Count)
                throw new InvalidOperationException("Diamond offer view count must match the catalog.");

            for (int i = 0; i < _shop.Offers.Count; i++)
            {
                DiamondOfferConfig offer = _shop.Offers[i];
                DiamondOfferView card = _view.Offers[i];
                card.ShowOffer(offer.Id, OfferTitle(offer), offer.Diamonds.ToString(), FormatPrice(offer.PriceRubles));
                card.PurchaseRequested += OnPurchaseRequested;
            }

            _view.RetryRequested += OnRetryRequested;

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            _purchaseSubscription = _purchaseCoordinator.Changed.Subscribe(Refresh);
            _balanceSubscription = _diamonds.Subscribe((_, _) => Refresh());

            Refresh();
        }

        public override void Dispose()
        {
            _canInteract = false;

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;

            _view.RetryRequested -= OnRetryRequested;

            _purchaseSubscription?.Dispose();
            _balanceSubscription?.Dispose();

            foreach (DiamondOfferView card in _view.Offers)
                card.PurchaseRequested -= OnPurchaseRequested;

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
            _view.ShowDiamonds(LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.DiamondBalance, new object[] { _diamonds.Value }));
            _view.ShowPurchaseStatus(GetStatus());
            bool canRetry = _purchaseCoordinator.HasPendingSave && _purchaseCoordinator.IsBusy == false;
            _view.SetRetryVisible(canRetry);
            _view.SetRetryEnabled(_canInteract && canRetry);

            for (int i = 0; i < _shop.Offers.Count; i++)
            {
                DiamondOfferConfig offer = _shop.Offers[i];
                DiamondOfferView card = _view.Offers[i];
                bool pending = _purchaseCoordinator.State == PurchaseStates.AwaitingResult && _shop.PendingOfferId == offer.Id;
                card.SetTitle(OfferTitle(offer));
                card.SetPrice(pending ? PendingPrice : FormatPrice(offer.PriceRubles));
                card.SetBuyEnabled(_canInteract && _shop.CanPurchase(offer.Id));
            }
        }

        private string GetStatus()
        {
            if (_purchaseCoordinator.IsSaving)
                return SavingMessage;

            if (_purchaseCoordinator.IsBusy)
                return PurchasingMessage;

            if (_purchaseCoordinator.HasPendingSave)
                return SaveFailedMessage;

            return _shop.LastOutcome switch
            {
                DiamondPurchaseOutcomes.Applied => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.PurchaseSuccessfulDiamondsReceived, new object[] { _shop.LastAppliedDiamonds }),
                DiamondPurchaseOutcomes.Declined => DeclinedMessage,
                DiamondPurchaseOutcomes.BalanceLimit => BalanceLimitMessage,
                DiamondPurchaseOutcomes.Duplicate => DuplicateMessage,
                DiamondPurchaseOutcomes.Failed => FailedMessage,
                _ => string.Empty
            };
        }

        private string OfferTitle(DiamondOfferConfig offer) => offer.Title.GetLocalizedString();

        private string FormatPrice(int rubles) => string.Format(PriceFormat, rubles);

        private void OnPurchaseRequested(string offerId)
        {
            if (_canInteract)
                _shop.TryPurchase(offerId);
        }

        private void OnRetryRequested()
        {
            if (_canInteract)
                _purchaseCoordinator.TryRetrySave();
        }

        private void OnSelectedLocaleChanged(Locale _) => Refresh();
    }
}
