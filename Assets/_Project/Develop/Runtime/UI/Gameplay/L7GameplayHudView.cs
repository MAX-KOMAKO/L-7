using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class L7GameplayHudView : MonoBehaviour, IView
    {
        public event Action ExitRequested;
        public event Action ContinueRequested;
        public event Action ConfirmExitRequested;
        public event Action<PlacementType> PlacementSelected;

        [SerializeField] private TMP_Text _campaignLevel;
        [SerializeField] private TMP_Text _health;
        [SerializeField] private TMP_Text _gold;
        [SerializeField] private TMP_Text _wave;
        [SerializeField] private TMP_Text _restTimer;

        [SerializeField] private GameObject _bonusPanel;
        [SerializeField] private RunBonusView _waveHealBonus;
        [SerializeField] private RunBonusView _firstEnemiesBonus;
        [SerializeField] private RunBonusView _clickDamageBonus;

        [SerializeField] private Button _exitRun;
        [SerializeField] private GameObject _exitConfirmation;
        [SerializeField] private Button _continueRun;
        [SerializeField] private Button _confirmExit;
        [SerializeField] private TMP_Text _confirmExitLabel;
        [SerializeField] private TMP_Text _exitSaveStatus;

        [SerializeField] private GameObject _placementPanel;
        [SerializeField] private Button _mineButton;
        [SerializeField] private Button _puddleButton;
        [SerializeField] private Button _turretButton;
        [SerializeField] private TMP_Text _mineCost;
        [SerializeField] private TMP_Text _puddleCost;
        [SerializeField] private TMP_Text _turretCost;
        [SerializeField] private GameObject _mineSelected;
        [SerializeField] private GameObject _puddleSelected;
        [SerializeField] private GameObject _turretSelected;

        private int _shownRestSeconds = -1;
        private Locale _shownRestLocale;

        public RunBonusView WaveHealBonus => _waveHealBonus;
        public RunBonusView FirstEnemiesBonus => _firstEnemiesBonus;
        public RunBonusView ClickDamageBonus => _clickDamageBonus;

        public void InitializeExit()
        {
            if (_exitRun == null || _exitConfirmation == null || _continueRun == null || _confirmExit == null
                || _confirmExitLabel == null || _exitSaveStatus == null || _continueRun == _confirmExit)
                throw new InvalidOperationException("Exit confirmation references are missing.");

            _exitRun.onClick.AddListener(OnExitRun);
            _continueRun.onClick.AddListener(OnContinueRun);
            _confirmExit.onClick.AddListener(OnConfirmExit);

            ShowExitConfirmation(false, false, false, string.Empty, LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Leave));
        }

        public void DisposeExit()
        {
            if (_exitRun != null)
                _exitRun.onClick.RemoveListener(OnExitRun);

            if (_continueRun != null)
                _continueRun.onClick.RemoveListener(OnContinueRun);

            if (_confirmExit != null)
                _confirmExit.onClick.RemoveListener(OnConfirmExit);
        }

        public void SetExitEnabled(bool enabled) => _exitRun.interactable = enabled;

        public void ShowExitConfirmation(bool visible, bool canContinue, bool canConfirm, string status, string confirmLabel)
        {
            _exitSaveStatus.text = status;
            _exitSaveStatus.gameObject.SetActive(string.IsNullOrEmpty(status) == false);
            _confirmExitLabel.text = confirmLabel;

            _continueRun.interactable = canContinue;
            _confirmExit.interactable = canConfirm;
            _exitConfirmation.SetActive(visible);
        }

        public void InitializePlacement(int mineCost, int puddleCost, int turretCost)
        {
            if (_placementPanel == null || _mineButton == null || _puddleButton == null || _turretButton == null
                || _mineCost == null || _puddleCost == null || _turretCost == null
                || _mineSelected == null || _puddleSelected == null || _turretSelected == null)
                throw new InvalidOperationException("Placement HUD references are missing.");

            ShowPlacementCosts(mineCost, puddleCost, turretCost);

            _mineButton.onClick.AddListener(OnMineClicked);
            _puddleButton.onClick.AddListener(OnPuddleClicked);
            _turretButton.onClick.AddListener(OnTurretClicked);
        }

        public void ShowPlacementCosts(int mineCost, int puddleCost, int turretCost)
        {
            _mineCost.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.PlacementGoldCost, new object[] { mineCost });
            _puddleCost.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.PlacementGoldCost, new object[] { puddleCost });
            _turretCost.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.PlacementGoldCost, new object[] { turretCost });
        }

        public void SetPlacementVisible(bool visible) => _placementPanel.SetActive(visible);

        public void DisposePlacement()
        {
            if (_mineButton != null)
                _mineButton.onClick.RemoveListener(OnMineClicked);

            if (_puddleButton != null)
                _puddleButton.onClick.RemoveListener(OnPuddleClicked);

            if (_turretButton != null)
                _turretButton.onClick.RemoveListener(OnTurretClicked);
        }

        public void ShowSelection(PlacementType type)
        {
            _mineSelected.SetActive(type == PlacementType.Mine);
            _puddleSelected.SetActive(type == PlacementType.Puddle);
            _turretSelected.SetActive(type == PlacementType.Turret);
        }

        public void ShowCampaignLevel(int levelNumber, int multiplier)
        {
            if (levelNumber == 0)
            {
                if (_campaignLevel != null)
                    _campaignLevel.gameObject.SetActive(false);

                return;
            }

            if (_campaignLevel == null)
                throw new InvalidOperationException("Campaign level HUD reference is missing.");

            _campaignLevel.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.CampaignLevelMultiplier, new object[] { levelNumber, multiplier });
            _campaignLevel.gameObject.SetActive(true);
        }

        public void ShowHealth(float current, float maximum) => _health.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.TowerHealth, new object[] { current, maximum });

        public void ShowGold(int amount) => _gold.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.GoldBalance, new object[] { amount });

        public void ShowWave(int current, int total) => _wave.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Wave, new object[] { current, total });

        public void ShowRestTime(float seconds)
        {
            int remainingSeconds = Mathf.CeilToInt(Mathf.Max(0, seconds));
            Locale locale = LocalizationSettings.SelectedLocale;

            if (_shownRestSeconds == remainingSeconds && _shownRestLocale == locale)
                return;

            _restTimer.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.RestTime, new object[] { remainingSeconds });

            _shownRestSeconds = remainingSeconds;
            _shownRestLocale = locale;
        }

        public void SetRestVisible(bool visible)
        {
            _restTimer.gameObject.SetActive(visible);
        }

        public void ValidateBonusReferences()
        {
            if (_bonusPanel == null || _waveHealBonus == null || _firstEnemiesBonus == null || _clickDamageBonus == null
                || _waveHealBonus == _firstEnemiesBonus || _waveHealBonus == _clickDamageBonus || _firstEnemiesBonus == _clickDamageBonus)
                throw new InvalidOperationException("Bonus HUD references are missing or duplicated.");

            _waveHealBonus.ValidateReferences();
            _firstEnemiesBonus.ValidateReferences();
            _clickDamageBonus.ValidateReferences();
        }

        public void SetBonusPanelVisible(bool visible) => _bonusPanel.SetActive(visible);

        private void OnExitRun() => ExitRequested?.Invoke();

        private void OnContinueRun() => ContinueRequested?.Invoke();

        private void OnConfirmExit() => ConfirmExitRequested?.Invoke();

        private void OnMineClicked() => PlacementSelected?.Invoke(PlacementType.Mine);

        private void OnPuddleClicked() => PlacementSelected?.Invoke(PlacementType.Puddle);

        private void OnTurretClicked() => PlacementSelected?.Invoke(PlacementType.Turret);
    }
}
