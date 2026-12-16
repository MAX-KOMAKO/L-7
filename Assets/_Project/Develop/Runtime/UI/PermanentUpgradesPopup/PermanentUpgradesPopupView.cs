using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.PermanentUpgradesPopup
{
    public class PermanentUpgradesPopupView : PopupViewBase, ILocalizedView
    {
        private LocalizationService _localization;
        public void InitializeLocalization(LocalizationService localization) => _localization = localization;

        public event Action RetryRequested;

        [field: SerializeField] public PermanentUpgradeView WaveHeal { get; private set; }
        [field: SerializeField] public PermanentUpgradeView FirstEnemiesDamage { get; private set; }
        [field: SerializeField] public PermanentUpgradeView ClickDamage { get; private set; }
        [SerializeField] private TMP_Text _diamonds;
        [SerializeField] private TMP_Text _saveStatus;
        [SerializeField] private Button _retry;

        public void ValidateReferences()
        {
            if (WaveHeal == null || FirstEnemiesDamage == null || ClickDamage == null || _diamonds == null
                || _saveStatus == null || _retry == null)
                throw new InvalidOperationException("PermanentUpgradesPopupView requires all references.");

            if (WaveHeal == FirstEnemiesDamage || WaveHeal == ClickDamage || FirstEnemiesDamage == ClickDamage)
                throw new InvalidOperationException("Upgrade cards must be distinct.");

            WaveHeal.ValidateReferences();
            FirstEnemiesDamage.ValidateReferences();
            ClickDamage.ValidateReferences();
        }

        public void ShowDiamonds(int amount) => _diamonds.text = _localization.Text($"Алмазы: {amount}", $"Diamonds: {amount}");
        public void ShowSaveStatus(string status) => _saveStatus.text = status;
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
