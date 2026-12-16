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
        private readonly LocalizationService _localization;
        private readonly DiamondShopService _shop;
        private readonly PurchaseSaveCoordinator _purchaseCoordinator;
        private readonly IReadOnlyVariable<int> _diamonds;
        private IDisposable _purchaseSubscription;
        private IDisposable _balanceSubscription;
        private bool _canInteract;

        public DiamondShopPopupPresenter(DiamondShopPopupView view, DiamondShopService shop,
            PurchaseSaveCoordinator purchaseCoordinator, WalletService wallet, ICoroutinesPerformer coroutines, LocalizationService localization) : base(coroutines)
        {
            _view = view;
            _localization = localization;
            _shop = shop;
            _purchaseCoordinator = purchaseCoordinator;
            _diamonds = wallet.GetCurrency(CurrencyTypes.Diamond);
        }

        protected override PopupViewBase PopupView => _view;

        private string PendingPrice => _localization.Text("Оплата…", "Payment…");
        private string BalanceFormat => _localization.Text("Алмазы: {0}", "Diamonds: {0}");
        private string SavingMessage => _localization.Text("Сохранение...", "Saving...");
        private string PurchasingMessage => _localization.Text("Тестовая оплата...", "Simulated payment...");
        private string SaveFailedMessage => _localization.Text("Не удалось сохранить. Повторите сохранение.", "Save failed. Retry saving.");
        private string AppliedMessage => _localization.Text("Покупка успешна! Получено алмазов: {0}.", "Purchase successful! Diamonds received: {0}.");
        private string DeclinedMessage => _localization.Text("Тестовая оплата отклонена.", "Simulated payment declined.");
        private string BalanceLimitMessage => _localization.Text("Достигнут предел баланса.", "Balance limit reached.");
        private string DuplicateMessage => _localization.Text("Покупка уже обработана.", "Purchase already processed.");
        private string FailedMessage => _localization.Text("Не удалось выполнить покупку.", "Purchase failed.");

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
            _view.ShowDiamonds(string.Format(BalanceFormat, _diamonds.Value));
            _view.ShowPurchaseStatus(GetStatus());
            bool canRetry = _purchaseCoordinator.HasPendingSave && _purchaseCoordinator.IsBusy == false;
            _view.SetRetryVisible(canRetry);
            _view.SetRetryEnabled(_canInteract && canRetry);

            for (int i = 0; i < _shop.Offers.Count; i++)
            {
                DiamondOfferConfig offer = _shop.Offers[i];
                DiamondOfferView card = _view.Offers[i];
                bool pending = _purchaseCoordinator.State == PurchaseStates.AwaitingResult && _shop.PendingOfferId == offer.Id;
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
                DiamondPurchaseOutcomes.Applied => string.Format(AppliedMessage, _shop.LastAppliedDiamonds),
                DiamondPurchaseOutcomes.Declined => DeclinedMessage,
                DiamondPurchaseOutcomes.BalanceLimit => BalanceLimitMessage,
                DiamondPurchaseOutcomes.Duplicate => DuplicateMessage,
                DiamondPurchaseOutcomes.Failed => FailedMessage,
                _ => string.Empty
            };
        }

        private string OfferTitle(DiamondOfferConfig offer)
        {
            if (_localization.IsEnglish == false) return offer.Title;
            return offer.Id switch
            {
                "diamonds_10" => "Mini", "diamonds_25" => "Starter", "diamonds_60" => "Basic", "diamonds_150" => "Large",
                "diamonds_350" => "Premium", "diamonds_800" => "Maximum", _ => offer.Diamonds.ToString()
            };
        }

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
    }
}
