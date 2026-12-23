using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Gameplay.States;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class ExitConfirmationPresenter : IPresenter
    {
        private readonly L7GameplayHudView _view;
        private readonly GameplayRunExitService _exit;
        private readonly GameResultService _result;
        private readonly IAudioPlayer _audioPlayer;

        private IDisposable _saveSubscription;
        private IDisposable _resultSubscription;
        private bool _exitOpen;

        public ExitConfirmationPresenter(L7GameplayHudView view, GameplayRunExitService exit,
            GameResultService result, IAudioPlayer audioPlayer)
        {
            _view = view;
            _exit = exit;
            _result = result;
            _audioPlayer = audioPlayer;
        }

        public void Initialize()
        {
            _view.InitializeExit();

            _view.ExitRequested += OnExitRequested;
            _view.ContinueRequested += OnContinueRequested;
            _view.ConfirmExitRequested += OnConfirmExitRequested;

            _saveSubscription = _exit.SaveState.Subscribe((_, _) => Render());
            _resultSubscription = _result.Result.Subscribe((_, _) => Render());

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            Render();
        }

        public void Dispose()
        {
            _view.ExitRequested -= OnExitRequested;
            _view.ContinueRequested -= OnContinueRequested;
            _view.ConfirmExitRequested -= OnConfirmExitRequested;

            _view.DisposeExit();

            _saveSubscription?.Dispose();
            _resultSubscription?.Dispose();

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
        }

        private void OnExitRequested()
        {
            if (_exitOpen || _exit.TryOpenExitConfirmation() == false)
                return;

            _exitOpen = true;
            Render();
            PlayClick();
        }

        private void OnContinueRequested()
        {
            if (_exitOpen == false || _exit.TryContinueRun() == false)
                return;

            _exitOpen = false;
            Render();
            PlayClick();
        }

        private void OnConfirmExitRequested()
        {
            if (_exitOpen == false)
                return;

            if (_exit.IsLeaving)
            {
                if (_exit.SaveState.Value == ResultSaveState.Failed)
                {
                    PlayClick();
                    _exit.TryRetrySave();
                }

                return;
            }

            if (_exit.TryLeaveRun())
                PlayClick();
        }

        private void Render()
        {
            bool finished = _result.Result.Value != null;

            _view.SetExitEnabled(finished == false && _exitOpen == false && _exit.CanLeaveRun);

            if (finished)
                _exitOpen = false;

            if (_exitOpen && _exit.IsLeaving)
            {
                ResultSaveState state = _exit.SaveState.Value;
                bool failed = state == ResultSaveState.Failed;
                string status = state switch
                {
                    ResultSaveState.Failed => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.SpendingSaveFailed),
                    ResultSaveState.Saved => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.ReturningToLevelSelection),
                    _ => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.SavingSpending)
                };

                _view.ShowExitConfirmation(true, false, failed, status,
                    failed ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.RetrySave) : LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Leave));
                return;
            }

            _view.ShowExitConfirmation(_exitOpen, _exitOpen, _exitOpen, string.Empty, LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Leave));
        }

        private void PlayClick()
        {
            try
            {
                _audioPlayer.PlayButtonClick();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private void OnSelectedLocaleChanged(Locale _) => Render();
    }
}
