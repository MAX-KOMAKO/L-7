using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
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
    public class GameResultService : IDisposable
    {
        public const string VictoryMessage = "Victory";
        public const string DefeatMessage = "Defeat";
        public const string ErrorMessage = "Game error. Run stopped.";

        private readonly PlayerStatsService _stats;
        private readonly WalletService _wallet;
        private readonly PlayerDataProvider _data;
        private readonly SceneSwitcherService _sceneSwitcher;
        private readonly ICoroutinesPerformer _coroutines;
        private readonly PermanentUpgradesService _upgrades;
        private readonly RunBonusesSnapshot _bonuses;
        private readonly LevelsProgressionService _progression;
        private readonly StageProviderService _stages;
        private readonly GameplayInputArgs _inputArgs;
        private readonly LevelsListConfig _campaign;
        private readonly int _campaignLevelNumber;
        private readonly IPauseService _pause;

        private readonly ReactiveVariable<string> _message = new(string.Empty);
        private readonly ReactiveVariable<ResultSaveState> _saveState = new();

        private Coroutine _resultRoutine;
        private bool _hasResult;
        private bool _isLeaving;
        private bool _isResultTransitionStarted;
        private bool _isDisposed;

        public GameResultService(PlayerStatsService stats, WalletService wallet, PlayerDataProvider data,
            SceneSwitcherService sceneSwitcher, ICoroutinesPerformer coroutines, PermanentUpgradesService upgrades,
            RunBonusesSnapshot bonuses, LevelsProgressionService progression, StageProviderService stages,
            GameplayInputArgs inputArgs, LevelsListConfig campaign, IPauseService pause)
        {
            _stats = stats;
            _wallet = wallet;
            _data = data;
            _sceneSwitcher = sceneSwitcher;
            _coroutines = coroutines;
            _upgrades = upgrades;
            _bonuses = bonuses;
            _progression = progression;
            _stages = stages;
            _inputArgs = inputArgs;
            _campaign = campaign;
            _campaignLevelNumber = inputArgs.LevelNumber;
            _pause = pause;
        }

        public IReadOnlyVariable<string> Message => _message;
        public IReadOnlyVariable<ResultSaveState> SaveState => _saveState;
        public bool CanLeaveRun => _hasResult == false && _isLeaving == false && _isDisposed == false;
        public bool IsLeaving => _isLeaving;
        public bool CanChooseResultAction => _hasResult && _isLeaving == false && _isDisposed == false
            && _isResultTransitionStarted == false && _saveState.Value == ResultSaveState.Saved;
        public bool CanStartNextLevel => CanChooseResultAction && LevelsListConfig.IsCampaignLevelNumber(_campaignLevelNumber)
            && _progression.CanPlayCampaignLevel(_campaignLevelNumber + 1);
        public int CompletedWaves { get; private set; }
        public int AwardedGold { get; private set; }
        public int AwardedDiamonds { get; private set; }

        public void Complete(bool won, int rewardGold, int rewardDiamond)
        {
            if (_hasResult || _isLeaving || _isDisposed)
                return;

            int completedWaves = GetCompletedWaves();
            ValidateResult(won, rewardGold, rewardDiamond, completedWaves);
            _hasResult = true;
            CompletedWaves = completedWaves;
            _upgrades.ConsumeRunCharges(_bonuses);

            if (_campaignLevelNumber != 0)
                _progression.RecordCampaignResult(_campaignLevelNumber, CompletedWaves);

            if (won)
            {
                AwardedGold = rewardGold;
                AwardedDiamonds = rewardDiamond;
                _wallet.Add(CurrencyTypes.Gold, rewardGold);
                _wallet.Add(CurrencyTypes.Diamond, rewardDiamond);
                _stats.AddWin();
            }
            else
            {
                _stats.AddDefeat();
            }

            _message.SetValueSafely(won ? VictoryMessage : DefeatMessage, Debug.LogException);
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
            => TrySwitchAfterResult(Scenes.L7Gameplay, _inputArgs);

        public bool TryStartNextLevel()
        {
            if (CanStartNextLevel == false)
                return false;

            var arguments = new GameplayInputArgs(_campaign.GetBy(_campaignLevelNumber + 1));
            return TrySwitchAfterResult(Scenes.L7Gameplay, arguments);
        }

        public bool TryExitResult()
            => TrySwitchAfterResult(Scenes.MainMenu, new MainMenuInputArgs(_campaignLevelNumber != 0));

        public void TryRetrySave()
        {
            if ((_hasResult || _isLeaving) && _isDisposed == false && _saveState.Value == ResultSaveState.Failed)
                StartSave();
        }

        public void Abort()
        {
            if (_hasResult || _isLeaving)
                return;

            Dispose();
            _message.SetValueSafely(ErrorMessage, Debug.LogException);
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

        private int GetCompletedWaves()
        {
            int completedWaves = _stages.CurrentStageNumber.Value;

            if (_stages.CurrentStageResult.Value != StageResults.Completed)
                completedWaves--;

            return Math.Max(0, Math.Min(completedWaves, _stages.StagesCount));
        }

        private void ValidateResult(bool won, int rewardGold, int rewardDiamond, int completedWaves)
        {
            _upgrades.ValidateRunConsumption(_bonuses);

            if (won && completedWaves != _stages.StagesCount)
                throw new InvalidOperationException("A victory requires all waves to be completed.");

            if (_campaignLevelNumber != 0)
                _progression.ValidateCampaignResult(_campaignLevelNumber, completedWaves);

            if ((won ? _stats.WinsCount.Value : _stats.DefeatsCount.Value) == int.MaxValue)
                throw new OverflowException();

            if (won)
            {
                ValidateReward(CurrencyTypes.Gold, rewardGold);
                ValidateReward(CurrencyTypes.Diamond, rewardDiamond);
            }
        }

        private void ValidateReward(CurrencyTypes currencyType, int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if (_wallet.CanAdd(currencyType, amount) == false)
                throw new OverflowException();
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
                yield return _sceneSwitcher.ProcessSwitchTo(Scenes.MainMenu, new MainMenuInputArgs(_campaignLevelNumber != 0));
        }
    }
}
