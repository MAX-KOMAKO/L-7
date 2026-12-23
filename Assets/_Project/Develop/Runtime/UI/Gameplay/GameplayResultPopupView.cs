using UnityEngine.Localization.Settings;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayResultPopupView : PopupViewBase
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

        public void RefreshActionLabels(bool exitWithoutSave)
        {
            _resultRestartLabel.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Restart);
            _resultNextLabel.text = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Next);
            _resultExitLabel.text = exitWithoutSave ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.ExitWithoutSaving) : LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Exit);
        }

        public void InitializeResultActions()
        {
            RefreshActionLabels(false);

            _resultRetry.onClick.AddListener(OnResultRetry);
            _resultRestart.onClick.AddListener(OnResultRestart);
            _resultNext.onClick.AddListener(OnResultNext);
            _resultExit.onClick.AddListener(OnResultExit);

            ShowResultActions(false, false, false, false);
        }

        public void DisposeResultActions()
        {
            if (_resultRetry != null)
                _resultRetry.onClick.RemoveListener(OnResultRetry);

            if (_resultRestart != null)
                _resultRestart.onClick.RemoveListener(OnResultRestart);

            if (_resultNext != null)
                _resultNext.onClick.RemoveListener(OnResultNext);

            if (_resultExit != null)
                _resultExit.onClick.RemoveListener(OnResultExit);
        }

        public void ShowResultActions(bool visible, bool canChoose, bool canStartNext, bool isError)
        {
            _resultRestart.gameObject.SetActive(isError == false);
            _resultNext.gameObject.SetActive(isError == false);

            _resultRestart.interactable = canChoose && isError == false;
            _resultNext.interactable = canChoose && canStartNext;
            _resultExit.interactable = canChoose;

            _resultActions.SetActive(visible);
        }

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

        private void OnResultRetry() => ResultRetryRequested?.Invoke();

        private void OnResultRestart() => ResultRestartRequested?.Invoke();

        private void OnResultNext() => ResultNextRequested?.Invoke();

        private void OnResultExit() => ResultExitRequested?.Invoke();
    }
}
