using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression;
using Assets._Project.Develop.Runtime.Meta.Infrastructure;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameplayRunExitService : IDisposable
    {
        private readonly GameResultService _result;
        private readonly PlayerDataProvider _data;
        private readonly SceneSwitcherService _sceneSwitcher;
        private readonly ICoroutinesPerformer _coroutines;
        private readonly LevelsProgressionService _progression;
        private readonly StageProviderService _stages;
        private readonly BuildingHolderService _building;
        private readonly GameplayInputArgs _inputArgs;
        private readonly LevelsListConfig _campaign;
        private readonly IPauseService _pause;
        private readonly ReactiveVariable<ResultSaveState> _saveState = new();

        private Coroutine _resultRoutine;
        private bool _isLeaving;
        private bool _isResultTransitionStarted;
        private bool _isDisposed;

        public GameplayRunExitService(GameResultService result, PlayerDataProvider data,
            SceneSwitcherService sceneSwitcher, ICoroutinesPerformer coroutines,
            LevelsProgressionService progression, StageProviderService stages, BuildingHolderService building,
            GameplayInputArgs inputArgs, LevelsListConfig campaign, IPauseService pause)
        {
            _result = result ?? throw new ArgumentNullException(nameof(result));
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _sceneSwitcher = sceneSwitcher ?? throw new ArgumentNullException(nameof(sceneSwitcher));
            _coroutines = coroutines ?? throw new ArgumentNullException(nameof(coroutines));
            _progression = progression ?? throw new ArgumentNullException(nameof(progression));
            _stages = stages ?? throw new ArgumentNullException(nameof(stages));
            _building = building ?? throw new ArgumentNullException(nameof(building));
            _inputArgs = inputArgs ?? throw new ArgumentNullException(nameof(inputArgs));
            _campaign = campaign ?? throw new ArgumentNullException(nameof(campaign));
            _pause = pause ?? throw new ArgumentNullException(nameof(pause));
        }

        public IReadOnlyVariable<ResultSaveState> SaveState => _saveState;
        public bool CanLeaveRun => _result.IsOpen && _isLeaving == false && _isDisposed == false;
        public bool IsLeaving => _isLeaving;
        public bool IsError => _result.Result.Value?.Outcome == GameOutcome.Error;
        public bool CanChooseResultAction => _result.Result.Value != null && _isLeaving == false && _isDisposed == false
            && _isResultTransitionStarted == false && (_saveState.Value == ResultSaveState.Saved
                || (IsError && _saveState.Value == ResultSaveState.Failed));
        public bool CanStartNextLevel => CanChooseResultAction && IsError == false
            && LevelsListConfig.IsCampaignLevelNumber(_inputArgs.LevelNumber)
            && _progression.CanPlayCampaignLevel(_inputArgs.LevelNumber + 1);

        public bool TryOpenExitConfirmation()
        {
            if (CanLeaveRun == false || _pause.IsPaused || _building.Building == null
                || _building.Building.CurrentHealth.Value <= 0
                || (_stages.HasNextStage() == false && _stages.CurrentStageResult.Value == StageResults.Completed))
                return false;

            _pause.Pause();

            return true;
        }

        public bool TryContinueRun()
        {
            if (CanLeaveRun == false || _pause.IsPaused == false)
                return false;

            _pause.Unpause();

            return true;
        }

        public void BeginResultSave()
        {
            if (_isDisposed || _result.Result.Value == null)
                return;

            _isLeaving = false;

            if (_saveState.Value == ResultSaveState.None)
                StartSave();
        }

        public bool TryLeaveRun()
        {
            if (CanLeaveRun == false || _pause.IsPaused == false)
                return false;

            _isLeaving = true;
            StartSave();

            return true;
        }

        public bool TryRestartRun()
            => IsError == false && TrySwitchAfterResult(Scenes.L7Gameplay, _inputArgs);

        public bool TryStartNextLevel()
        {
            if (CanStartNextLevel == false)
                return false;

            var arguments = new GameplayInputArgs(_campaign.GetBy(_inputArgs.LevelNumber + 1));

            return TrySwitchAfterResult(Scenes.L7Gameplay, arguments);
        }

        public bool TryExitResult()
            => TrySwitchAfterResult(Scenes.MainMenu, new MainMenuInputArgs(_inputArgs.LevelNumber != 0));

        public void TryRetrySave()
        {
            if ((_result.Result.Value != null || _isLeaving) && _isDisposed == false
                && _isResultTransitionStarted == false && _saveState.Value == ResultSaveState.Failed)
                StartSave();
        }

        public void Dispose()
        {
            _isDisposed = true;

            if (_resultRoutine == null)
                return;

            _coroutines.StopPerform(_resultRoutine);
            _resultRoutine = null;
        }

        private bool TrySwitchAfterResult(string scene, IInputSceneArgs arguments)
        {
            if (CanChooseResultAction == false)
                return false;

            _isResultTransitionStarted = true;

            try
            {
                _resultRoutine = _coroutines.StartPerform(SwitchAfterResult(scene, arguments));

                return true;
            }
            catch (Exception exception)
            {
                _isResultTransitionStarted = false;
                _resultRoutine = null;
                Debug.LogException(exception);

                return false;
            }
        }

        private IEnumerator SwitchAfterResult(string scene, IInputSceneArgs arguments)
        {
            yield return null;

            _resultRoutine = null;
            yield return _sceneSwitcher.ProcessSwitchTo(scene, arguments);
        }

        private void StartSave()
        {
            _saveState.SetValueSafely(ResultSaveState.Saving, Debug.LogException);

            try
            {
                _resultRoutine = _coroutines.StartPerform(SaveResultAndLeaveIfRequested());
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                _resultRoutine = null;
                _saveState.SetValueSafely(ResultSaveState.Failed, Debug.LogException);
            }
        }

        private IEnumerator SaveResultAndLeaveIfRequested()
        {
            yield return null;

            bool saved = false;
            Stack<IEnumerator> operations = new();
            operations.Push(_data.SaveAsync(() => saved = true));

            try
            {
                while (operations.Count > 0)
                {
                    IEnumerator operation = operations.Peek();
                    object step;

                    try
                    {
                        if (operation.MoveNext() == false)
                        {
                            operations.Pop();
                            (operation as IDisposable)?.Dispose();
                            continue;
                        }

                        step = operation.Current;
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                        saved = false;
                        break;
                    }

                    if (step is IEnumerator nested)
                        operations.Push(nested);
                    else
                        yield return step;
                }
            }
            finally
            {
                while (operations.Count > 0)
                {
                    try
                    {
                        (operations.Pop() as IDisposable)?.Dispose();
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                    }
                }
            }

            if (saved == false)
            {
                _resultRoutine = null;
                _saveState.SetValueSafely(ResultSaveState.Failed, Debug.LogException);

                yield break;
            }

            _resultRoutine = null;
            _saveState.SetValueSafely(ResultSaveState.Saved, Debug.LogException);

            if (_isLeaving)
                yield return _sceneSwitcher.ProcessSwitchTo(Scenes.MainMenu, new MainMenuInputArgs(_inputArgs.LevelNumber != 0));
        }
    }
}
