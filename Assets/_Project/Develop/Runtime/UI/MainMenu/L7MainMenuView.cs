using UnityEngine.Localization.Settings;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class L7MainMenuView : MonoBehaviour, IView
    {
        public event Action PlayRequested;
        public event Action HowToPlayRequested;
        public event Action ExitRequested;
        public event Action UpgradesRequested;
        public event Action DiamondShopRequested;
        public event Action SettingsRequested;

        [SerializeField] private Button _play;
        [SerializeField] private Button _howToPlay;
        [SerializeField] private Button _exit;
        [SerializeField] private Button _upgrades;
        [SerializeField] private Button _diamondShop;
        [SerializeField] private Button _settings;
        [SerializeField] private TMP_Text _diamonds;
        [SerializeField] private TMP_Text _saveWarning;
        [SerializeField] private TMP_Text _gold;
        [SerializeField] private TMP_Text _wins;
        [SerializeField] private TMP_Text _defeats;
        [SerializeField] private GameObject _exitOverlay;

        private void OnEnable()
        {
            _play.onClick.AddListener(OnPlay);

            if (_settings != null) _settings.onClick.AddListener(OnSettings);
            _exit.onClick.AddListener(OnExit);

            if (_upgrades != null)
                _upgrades.onClick.AddListener(OnUpgrades);

            if (_diamondShop != null)
                _diamondShop.onClick.AddListener(OnDiamondShop);

            if (_howToPlay != null)
                _howToPlay.onClick.AddListener(OnHowToPlay);
        }

        private void OnDisable()
        {
            _play.onClick.RemoveListener(OnPlay);

            if (_settings != null) _settings.onClick.RemoveListener(OnSettings);
            _exit.onClick.RemoveListener(OnExit);

            if (_upgrades != null)
                _upgrades.onClick.RemoveListener(OnUpgrades);

            if (_diamondShop != null)
                _diamondShop.onClick.RemoveListener(OnDiamondShop);

            if (_howToPlay != null)
                _howToPlay.onClick.RemoveListener(OnHowToPlay);
        }

        public void ValidateUpgradeReferences()
        {
            if (_settings == null || _upgrades == null || _diamondShop == null || _diamonds == null || _saveWarning == null)
                throw new InvalidOperationException("Main menu requires both shop buttons, diamonds and save warning references.");
        }

        public void ShowDiamonds(int amount) => _diamonds.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.DiamondBalance, new object[] { amount });

        public void ShowSaveWarning(string warning) => _saveWarning.text = warning;

        public void SetUpgradesEnabled(bool enabled) => _upgrades.interactable = enabled;

        public void SetDiamondShopEnabled(bool enabled) => _diamondShop.interactable = enabled;

        public void ShowGold(int amount) => _gold.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.GoldBalance, new object[] { amount });

        public void ShowWins(int amount) => _wins.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Wins, new object[] { amount });

        public void ShowDefeats(int amount) => _defeats.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Defeats, new object[] { amount });

        public void SetPlayEnabled(bool enabled) => _play.interactable = enabled;

        public void SetHowToPlayEnabled(bool enabled)
        {
            if (_howToPlay != null)
                _howToPlay.interactable = enabled;
        }

        public void SetExitEnabled(bool enabled) => _exit.interactable = enabled;

        public void SetExitOverlayVisible(bool visible)
        {
            if (_exitOverlay != null)
                _exitOverlay.SetActive(visible);
        }

        private void OnPlay() => PlayRequested?.Invoke();

        private void OnHowToPlay() => HowToPlayRequested?.Invoke();

        private void OnExit() => ExitRequested?.Invoke();

        private void OnUpgrades() => UpgradesRequested?.Invoke();

        public void SetSettingsEnabled(bool enabled) => _settings.interactable = enabled;

        private void OnSettings() => SettingsRequested?.Invoke();

        private void OnDiamondShop() => DiamondShopRequested?.Invoke();
    }
}
