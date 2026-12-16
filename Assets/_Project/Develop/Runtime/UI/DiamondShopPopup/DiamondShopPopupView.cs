using Assets._Project.Develop.Runtime.UI.Core;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.DiamondShopPopup
{
    public class DiamondShopPopupView : PopupViewBase
    {
        public event Action RetryRequested;

        [SerializeField] private DiamondOfferView[] _offers;
        [SerializeField] private TMP_Text _diamonds;
        [SerializeField] private TMP_Text _purchaseStatus;
        [SerializeField] private Button _retry;

        public IReadOnlyList<DiamondOfferView> Offers => _offers;

        public void ValidateReferences()
        {
            if (_offers == null || _offers.Length == 0 || _diamonds == null || _purchaseStatus == null || _retry == null)
                throw new InvalidOperationException("DiamondShopPopupView requires all references.");

            HashSet<DiamondOfferView> uniqueOffers = new();

            foreach (DiamondOfferView offer in _offers)
            {
                if (offer == null || uniqueOffers.Add(offer) == false)
                    throw new InvalidOperationException("Diamond offer cards must be assigned and distinct.");

                offer.ValidateReferences();
            }
        }

        public void ShowDiamonds(string balance) => _diamonds.text = balance;
        public void ShowPurchaseStatus(string status) => _purchaseStatus.text = status;
        public void SetRetryVisible(bool visible) => _retry.gameObject.SetActive(visible);
        public void SetRetryEnabled(bool enabled) => _retry.interactable = enabled;

        private void OnEnable()
        {
            if (_retry != null)
                _retry.onClick.AddListener(OnRetry);
        }

        private void OnDisable()
        {
            if (_retry != null)
                _retry.onClick.RemoveListener(OnRetry);
        }

        private void OnRetry() => RetryRequested?.Invoke();
    }
}
