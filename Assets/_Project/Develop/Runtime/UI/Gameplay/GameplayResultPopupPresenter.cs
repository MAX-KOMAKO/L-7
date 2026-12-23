using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayResultPopupPresenter : PopupPresenterBase
    {
        private readonly GameplayResultPopupView _view;
        private readonly GameResultService _result;
        private readonly GameplayRunExitService _exit;
        private readonly StageProviderService _stages;
        private readonly IAudioPlayer _audioPlayer;

        private IDisposable _saveSubscription;
        private bool _canInteract;

        public GameplayResultPopupPresenter(GameplayResultPopupView view, GameResultService result,
            GameplayRunExitService exit, StageProviderService stages,
            IAudioPlayer audioPlayer, ICoroutinesPerformer coroutines) : base(coroutines)
        {
            _view = view;
            _result = result;
            _exit = exit;
            _stages = stages;
            _audioPlayer = audioPlayer;
        }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();
            _view.ValidateResultReferences(_stages.StagesCount);
            _view.InitializeResultActions();

            _view.ResultRetryRequested += OnRetry;
            _view.ResultRestartRequested += OnRestart;
            _view.ResultNextRequested += OnNext;
            _view.ResultExitRequested += OnExit;

            _saveSubscription = _exit.SaveState.Subscribe((_, _) => Render());

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            Render();

            GameOutcome outcome = _result.Result.Value.Outcome;

            if (outcome != GameOutcome.Error)
            {
                try
                {
                    _audioPlayer.PlayResult(outcome == GameOutcome.Victory);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        public override void Dispose()
        {
            _canInteract = false;

            _view.ResultRetryRequested -= OnRetry;
            _view.ResultRestartRequested -= OnRestart;
            _view.ResultNextRequested -= OnNext;
            _view.ResultExitRequested -= OnExit;

            _view.DisposeResultActions();

            _saveSubscription?.Dispose();

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;

            base.Dispose();
        }

        protected override void OnPostShow()
        {
            base.OnPostShow();
            _canInteract = true;
            Render();
        }

        protected override void OnPreHide()
        {
            _canInteract = false;
            Render();
            base.OnPreHide();
        }

        private void Render()
        {
            GameResult result = _result.Result.Value;
            bool isError = result.Outcome == GameOutcome.Error;
            bool won = result.Outcome == GameOutcome.Victory;

            if (isError)
            {
                _view.ShowResult(LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.GameErrorBattleStopped),
                    false, string.Empty, string.Empty, 0, string.Empty, string.Empty);
            }
            else
            {
                int completedWaves = result.CompletedWaves;
                string progress = LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.CompletedWavesProgress, new object[] { completedWaves, _stages.StagesCount });
                string description = won ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.TheTowerSurvivedAllWavesDefeated)
                    : LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.TheTowerWasDestroyedTryAgain);
                string gold = won ? $"+{result.AwardedGold}" : string.Empty;
                string diamonds = won ? $"+{result.AwardedDiamonds}" : string.Empty;

                _view.ShowResult(won ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Victory) : LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Defeat),
                    won, description, progress, completedWaves, gold, diamonds);
            }

            ResultSaveState state = _exit.SaveState.Value;
            bool failed = state == ResultSaveState.Failed;
            string status = state switch
            {
                ResultSaveState.Saving => isError ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.SavingSpending) : LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.SavingResult),
                ResultSaveState.Failed => isError ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.EmergencySaveFailed)
                    : LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.ResultSaveFailed),
                _ => string.Empty
            };

            _view.RefreshActionLabels(isError && failed);
            _view.ShowSaveStatus(status, failed && _canInteract);
            _view.ShowResultActions(true, _canInteract && _exit.CanChooseResultAction, _exit.CanStartNextLevel, isError);
        }

        private void OnRetry()
        {
            if (_canInteract == false || _exit.SaveState.Value != ResultSaveState.Failed)
                return;

            PlayClick();
            _exit.TryRetrySave();
        }

        private void OnRestart()
        {
            if (_canInteract && _exit.TryRestartRun())
                OnActionAccepted();
        }

        private void OnNext()
        {
            if (_canInteract && _exit.TryStartNextLevel())
                OnActionAccepted();
        }

        private void OnExit()
        {
            if (_canInteract && _exit.TryExitResult())
                OnActionAccepted();
        }

        private void OnActionAccepted()
        {
            _canInteract = false;
            Render();
            PlayClick();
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
