using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.PermanentUpgradesPopup
{
    public class PermanentUpgradeView : MonoBehaviour, IView
    {
        public event Action BuyRequested;
        public event Action ChargeRequested;

        private const int LevelIndicatorsCount = 3;
        private static readonly Color InactiveColor = new Color32(109, 112, 122, 255);

        [SerializeField] private Button _buy;
        [SerializeField] private Button _chargeBuy;
        [SerializeField] private TMP_Text _chargePrice;
        [SerializeField] private TMP_Text _chargeStock;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _level;
        [SerializeField] private TMP_Text _current;
        [SerializeField] private TMP_Text _next;
        [SerializeField] private TMP_Text _price;
        [SerializeField] private TMP_Text _ownedStatus;
        [SerializeField] private Image _abilityIcon;
        [SerializeField] private Image[] _levelIndicators;
        [SerializeField] private Color _accentColor = Color.white;

        public void ValidateReferences()
        {
            if (_chargeBuy == null || _chargePrice == null || _chargeStock == null || _description == null
                || _buy == null || _title == null || _level == null || _current == null || _next == null || _price == null
                || _ownedStatus == null || _abilityIcon == null || _levelIndicators == null || _levelIndicators.Length != LevelIndicatorsCount)
                throw new InvalidOperationException("PermanentUpgradeView requires all references.");

            foreach (Image indicator in _levelIndicators)
                if (indicator == null)
                    throw new InvalidOperationException("Upgrade level indicator is missing.");
        }

        public void SetTitle(string title) => _title.text = title;
        public void SetDescription(string description) => _description.text = description;

        public void ShowCharge(string stock, string price, bool canBuy)
        {
            _chargeStock.text = stock;
            _chargePrice.text = price;
            _chargeBuy.interactable = canBuy;
        }

        public void SetUpgradeVisible(bool visible)
        {
            _buy.gameObject.SetActive(visible);
            _next.gameObject.SetActive(visible);
        }

        public void SetLevel(string level) => _level.text = level;
        public void SetCurrent(string current) => _current.text = current;
        public void SetNext(string next) => _next.text = next;
        public void SetPrice(string price) => _price.text = price;
        public void SetBuyEnabled(bool enabled) => _buy.interactable = enabled;

        public void ShowOwnership(string status, int level)
        {
            _ownedStatus.text = status;
            _ownedStatus.gameObject.SetActive(string.IsNullOrEmpty(status) == false);
            _abilityIcon.color = level > 0 ? _accentColor : InactiveColor;
            _ownedStatus.color = _abilityIcon.color;

            for (int i = 0; i < _levelIndicators.Length; i++)
                _levelIndicators[i].color = i < level ? _accentColor : InactiveColor;
        }

        private void OnEnable()
        {
            if (_buy != null)
                _buy.onClick.AddListener(OnBuy);

            if (_chargeBuy != null)
                _chargeBuy.onClick.AddListener(OnCharge);
        }

        private void OnDisable()
        {
            if (_buy != null)
                _buy.onClick.RemoveListener(OnBuy);

            if (_chargeBuy != null)
                _chargeBuy.onClick.RemoveListener(OnCharge);
        }

        private void OnBuy() => BuyRequested?.Invoke();
        private void OnCharge() => ChargeRequested?.Invoke();
    }
}
