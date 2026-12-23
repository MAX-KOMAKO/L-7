using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.DiamondShopPopup
{
    public class DiamondOfferView : MonoBehaviour, IView
    {
        public event Action<string> PurchaseRequested;

        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _amount;
        [SerializeField] private TMP_Text _price;
        [SerializeField] private Button _buy;

        private string _offerId;

        public void ValidateReferences()
        {
            if (_title == null || _amount == null || _price == null || _buy == null)
                throw new InvalidOperationException("DiamondOfferView requires all references.");
        }

        public void ShowOffer(string offerId, string title, string amount, string price)
        {
            _offerId = offerId;
            _title.text = title;
            _amount.text = amount;
            _price.text = price;
        }

        public void SetTitle(string title) => _title.text = title;

        public void SetPrice(string price) => _price.text = price;

        public void SetBuyEnabled(bool enabled) => _buy.interactable = enabled;

        private void OnEnable()
        {
            if (_buy != null)
            {
                _buy.interactable = false;
                _buy.onClick.AddListener(OnBuy);
            }
        }

        private void OnDisable()
        {
            if (_buy != null)
                _buy.onClick.RemoveListener(OnBuy);
        }

        private void OnBuy() => PurchaseRequested?.Invoke(_offerId);
    }
}
