using Assets._Project.Develop.Runtime.Configs.Meta.DiamondShop;
using Assets._Project.Develop.Runtime.Meta.Features.Purchases;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Meta.Features.DiamondShop
{
    public class DiamondShopService
    {
        private readonly DiamondShopConfig _config;
        private readonly WalletService _wallet;
        private readonly IPurchaseProvider _purchaseProvider;
        private readonly PurchaseSaveCoordinator _purchaseCoordinator;
        private readonly HashSet<string> _processedTransactions = new();

        public DiamondShopService(DiamondShopConfig config, WalletService wallet, IPurchaseProvider purchaseProvider,
            PurchaseSaveCoordinator purchaseCoordinator)
        {
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _purchaseProvider = purchaseProvider ?? throw new ArgumentNullException(nameof(purchaseProvider));
            _purchaseCoordinator = purchaseCoordinator ?? throw new ArgumentNullException(nameof(purchaseCoordinator));
            _config.Validate();
        }

        public IReadOnlyList<DiamondOfferConfig> Offers => _config.Offers;
        public DiamondPurchaseOutcomes LastOutcome { get; private set; }
        public string PendingOfferId { get; private set; }
        public int LastAppliedDiamonds { get; private set; }

        public bool CanPurchase(string offerId)
        {
            DiamondOfferConfig offer = GetOffer(offerId);
            return CanPurchaseOffer(offer);
        }

        public bool TryPurchase(string offerId)
        {
            DiamondOfferConfig offer = GetOffer(offerId);

            if (CanPurchaseOffer(offer) == false)
                return false;

            PendingOfferId = offer.Id;

            if (_purchaseCoordinator.TryBegin(out Guid operationId) == false)
            {
                PendingOfferId = null;
                return false;
            }

            LastOutcome = DiamondPurchaseOutcomes.None;
            LastAppliedDiamonds = 0;

            try
            {
                _purchaseProvider.PurchaseAsync(offer.Id, result => OnPurchaseCompleted(operationId, offer, result));
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);

                if (_purchaseCoordinator.IsAwaitingResult(operationId) == false)
                    return true;

                PendingOfferId = null;
                LastOutcome = DiamondPurchaseOutcomes.Failed;
                _purchaseCoordinator.TryCancel(operationId);
                return false;
            }
        }

        private bool CanPurchaseOffer(DiamondOfferConfig offer)
            => _purchaseCoordinator.CanStartRun && _wallet.CanAdd(CurrencyTypes.Diamond, offer.Diamonds);

        private DiamondOfferConfig GetOffer(string offerId)
        {
            foreach (DiamondOfferConfig offer in Offers)
            {
                if (offer.Id == offerId)
                    return offer;
            }

            throw new ArgumentException($"Unknown diamond offer: {offerId}.", nameof(offerId));
        }

        private void OnPurchaseCompleted(Guid operationId, DiamondOfferConfig offer, PurchaseResult result)
        {
            if (_purchaseCoordinator.IsAwaitingResult(operationId) == false)
                return;

            PendingOfferId = null;

            if (result == null || result.IsSuccessful == false)
            {
                LastOutcome = result == null ? DiamondPurchaseOutcomes.Failed : DiamondPurchaseOutcomes.Declined;
                _purchaseCoordinator.TryCancel(operationId);
                return;
            }

            try
            {
                _purchaseCoordinator.TryComplete(operationId, () => TryApplyOffer(offer, result.TransactionId));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private bool TryApplyOffer(DiamondOfferConfig offer, string transactionId)
        {
            if (_processedTransactions.Add(transactionId) == false)
            {
                LastOutcome = DiamondPurchaseOutcomes.Duplicate;
                return false;
            }

            try
            {
                if (_wallet.TryAdd(CurrencyTypes.Diamond, offer.Diamonds))
                {
                    LastAppliedDiamonds = offer.Diamonds;
                    LastOutcome = DiamondPurchaseOutcomes.Applied;
                    return true;
                }
            }
            catch
            {
                _processedTransactions.Remove(transactionId);
                LastOutcome = DiamondPurchaseOutcomes.Failed;
                throw;
            }

            _processedTransactions.Remove(transactionId);
            LastOutcome = DiamondPurchaseOutcomes.BalanceLimit;
            return false;
        }
    }
}
