using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class L7GameplayHudView : MonoBehaviour, IView, ILocalizedView
    {

        private const float ResultGlowAlpha = 0.16f;

        private static readonly Color32 VictoryColor = new(114, 245, 176, 255);
        private static readonly Color32 DefeatColor = new(255, 112, 156, 255);
        private static readonly Color32 EarnedStarColor = new(104, 234, 255, 255);
        private static readonly Color32 UnearnedStarColor = new(167, 169, 176, 255);

        public event Action ResultRetryRequested;
        public event Action ResultRestartRequested;
        public event Action ResultNextRequested;
        public event Action ResultExitRequested;
        public event Action ExitRequested;
        public event Action ContinueRequested;
        public event Action ConfirmExitRequested;
        public event Action<PlacementType> PlacementSelected;

        [SerializeField] private TMP_Text _campaignLevel;
        [SerializeField] private TMP_Text _health;
        [SerializeField] private TMP_Text _gold;
        [SerializeField] private TMP_Text _wave;
        [SerializeField] private TMP_Text _restTimer;

        [SerializeField] private TMP_Text _result;
        [SerializeField] private Image _resultFrame;
        [SerializeField] private Outline _resultGlow;
        [SerializeField] private TMP_Text _resultProgress;
        [SerializeField] private TMP_Text _resultDescription;
        [SerializeField] private TMP_Text _resultGold;
        [SerializeField] private TMP_Text _resultDiamonds;
        [SerializeField] private GameObject _resultStarsRoot;
        [SerializeField] private Image[] _resultStars;
        [SerializeField] private GameObject[] _resultStarGlows;

        [SerializeField] private TMP_Text _resultSaveStatus;
        [SerializeField] private Button _resultRetry;
        [SerializeField] private GameObject _resultActions;
        [SerializeField] private Button _resultRestart;
        [SerializeField] private TMP_Text _resultRestartLabel;
        [SerializeField] private Button _resultNext;
        [SerializeField] private TMP_Text _resultNextLabel;
        [SerializeField] private Button _resultExit;
        [SerializeField] private TMP_Text _resultExitLabel;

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

        private LocalizationService _localization;

        public RunBonusView WaveHealBonus => _waveHealBonus;
        public RunBonusView FirstEnemiesBonus => _firstEnemiesBonus;
        public RunBonusView ClickDamageBonus => _clickDamageBonus;

        private string CostFormat => _localization.Text("{0} зол.", "{0} gold");
        private string HealthFormat => _localization.Text("Башня: {0}/{1}", "Tower: {0}/{1}");
        private string WaveFormat => _localization.Text("Волна: {0}/{1}", "Wave: {0}/{1}");
        private string RestTimeFormat => _localization.Text("Подготовка: {0} с", "Preparation: {0} s");

        public void InitializeLocalization(LocalizationService localization) => _localization = localization;

        public void InitializeExit()
        {
            if (_exitRun == null || _exitConfirmation == null || _continueRun == null || _confirmExit == null
                || _confirmExitLabel == null || _exitSaveStatus == null || _continueRun == _confirmExit)
                throw new InvalidOperationException("Exit confirmation references are missing.");

            _exitRun.onClick.AddListener(OnExitRun);
            _continueRun.onClick.AddListener(OnContinueRun);
            _confirmExit.onClick.AddListener(OnConfirmExit);
            ShowExitConfirmation(false, false, false, string.Empty, _localization.Text("Выйти", "Leave"));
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

            _mineCost.SetText(CostFormat, mineCost);
            _puddleCost.SetText(CostFormat, puddleCost);
            _turretCost.SetText(CostFormat, turretCost);
            _mineButton.onClick.AddListener(OnMineClicked);
            _puddleButton.onClick.AddListener(OnPuddleClicked);
            _turretButton.onClick.AddListener(OnTurretClicked);
        }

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

            _campaignLevel.text = _localization.Text($"Уровень {levelNumber} ×{multiplier}", $"Level {levelNumber} ×{multiplier}");
            _campaignLevel.gameObject.SetActive(true);
        }

        public void ShowHealth(float current, float maximum) => _health.SetText(HealthFormat, current, maximum);

        public void ShowGold(int amount) => _gold.text = _localization.Text($"Золото: {amount}", $"Gold: {amount}");

        public void ShowWave(int current, int total) => _wave.SetText(WaveFormat, current, total);

        public void ShowRestTime(float seconds)
        {
            int remainingSeconds = Mathf.CeilToInt(Mathf.Max(0, seconds));
            _restTimer.SetText(RestTimeFormat, remainingSeconds);
        }

        public void SetRestVisible(bool visible)
        {
            _restTimer.gameObject.SetActive(visible);
            _placementPanel.SetActive(visible);
        }

        public void ValidateResultReferences(int wavesCount)
        {
            if (_result == null || _resultFrame == null || _resultGlow == null || _resultProgress == null
                || _resultDescription == null || _resultGold == null || _resultDiamonds == null
                || _resultStarsRoot == null || _resultStars == null || _resultStarGlows == null
                || _resultSaveStatus == null || _resultRetry == null
                || _resultStars.Length != wavesCount || _resultStarGlows.Length != wavesCount)
                throw new InvalidOperationException("Result HUD references are missing or wave count does not match stars.");

            if (_resultActions == null || _resultRestart == null || _resultRestartLabel == null
                || _resultNext == null || _resultNextLabel == null || _resultExit == null || _resultExitLabel == null
                || _resultRestart == _resultNext || _resultRestart == _resultExit || _resultNext == _resultExit
                || _resultRestart == _resultRetry || _resultNext == _resultRetry || _resultExit == _resultRetry
                || _resultRestartLabel == _resultNextLabel || _resultRestartLabel == _resultExitLabel || _resultNextLabel == _resultExitLabel)
                throw new InvalidOperationException("Result action references are missing or duplicated.");

            for (int i = 0; i < wavesCount; i++)
                if (_resultStars[i] == null || _resultStarGlows[i] == null)
                    throw new InvalidOperationException("Result star references are missing.");
        }

        public void InitializeBonusesAndRetry()
        {
            if (_bonusPanel == null || _waveHealBonus == null || _firstEnemiesBonus == null || _clickDamageBonus == null
                || _waveHealBonus == _firstEnemiesBonus || _waveHealBonus == _clickDamageBonus || _firstEnemiesBonus == _clickDamageBonus)
                throw new InvalidOperationException("Bonus HUD references are missing or duplicated.");

            _waveHealBonus.ValidateReferences();
            _firstEnemiesBonus.ValidateReferences();
            _clickDamageBonus.ValidateReferences();
            _resultRetry.onClick.AddListener(OnResultRetry);
        }

        public void DisposeBonusesAndRetry()
        {
            if (_resultRetry != null)
                _resultRetry.onClick.RemoveListener(OnResultRetry);
        }

        public void InitializeResultActions()
        {
            _resultRestartLabel.text = _localization.Text("Заново", "Restart");
            _resultNextLabel.text = _localization.Text("Дальше", "Next");
            _resultExitLabel.text = _localization.Text("Выйти", "Exit");
            _resultRestart.onClick.AddListener(OnResultRestart);
            _resultNext.onClick.AddListener(OnResultNext);
            _resultExit.onClick.AddListener(OnResultExit);
            ShowResultActions(false, false, false);
        }

        public void DisposeResultActions()
        {
            if (_resultRestart != null)
                _resultRestart.onClick.RemoveListener(OnResultRestart);
            if (_resultNext != null)
                _resultNext.onClick.RemoveListener(OnResultNext);
            if (_resultExit != null)
                _resultExit.onClick.RemoveListener(OnResultExit);
        }

        public void ShowResultActions(bool visible, bool canChoose, bool canStartNext)
        {
            _resultRestart.interactable = canChoose;
            _resultNext.interactable = canChoose && canStartNext;
            _resultExit.interactable = canChoose;
            _resultActions.SetActive(visible);
        }

        public void SetBonusPanelVisible(bool visible) => _bonusPanel.SetActive(visible);

        public void ShowSaveStatus(string status, bool canRetry)
        {
            _resultSaveStatus.text = status;
            _resultSaveStatus.gameObject.SetActive(string.IsNullOrEmpty(status) == false);
            _resultRetry.gameObject.SetActive(canRetry);
            _resultRetry.interactable = canRetry;
        }

        public void ShowResult(string title, bool positive, string description, string progress,
            int earnedStars, string gold, string diamonds)
        {
            bool visible = string.IsNullOrEmpty(title) == false;
            _result.text = title;
            _resultDescription.text = description;
            _resultProgress.text = progress;
            _resultProgress.gameObject.SetActive(string.IsNullOrEmpty(progress) == false);
            _resultDescription.gameObject.SetActive(string.IsNullOrEmpty(description) == false);
            _resultGold.text = gold;
            _resultGold.gameObject.SetActive(string.IsNullOrEmpty(gold) == false);
            _resultDiamonds.text = diamonds;
            _resultDiamonds.gameObject.SetActive(string.IsNullOrEmpty(diamonds) == false);
            _resultStarsRoot.SetActive(string.IsNullOrEmpty(progress) == false);

            for (int i = 0; i < _resultStars.Length; i++)
            {
                bool earned = i < earnedStars;
                _resultStars[i].color = earned ? EarnedStarColor : UnearnedStarColor;
                _resultStarGlows[i].SetActive(earned);
            }

            if (visible)
            {
                Color32 accent = positive ? VictoryColor : DefeatColor;
                _result.color = accent;
                _resultFrame.color = accent;

                Color glow = accent;
                glow.a = ResultGlowAlpha;
                _resultGlow.effectColor = glow;
            }

            _resultFrame.gameObject.SetActive(visible);
        }

        private void OnExitRun() => ExitRequested?.Invoke();
        private void OnContinueRun() => ContinueRequested?.Invoke();
        private void OnConfirmExit() => ConfirmExitRequested?.Invoke();
        private void OnMineClicked() => PlacementSelected?.Invoke(PlacementType.Mine);
        private void OnPuddleClicked() => PlacementSelected?.Invoke(PlacementType.Puddle);
        private void OnTurretClicked() => PlacementSelected?.Invoke(PlacementType.Turret);
        private void OnResultRetry() => ResultRetryRequested?.Invoke();
        private void OnResultRestart() => ResultRestartRequested?.Invoke();
        private void OnResultNext() => ResultNextRequested?.Invoke();
        private void OnResultExit() => ResultExitRequested?.Invoke();
    }
}
