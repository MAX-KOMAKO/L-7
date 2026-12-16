using System.Collections.Generic;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using UnityEngine;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class L7GameplayHudPresenter : IPresenter
    {
        private readonly L7GameplayHudView _view;
        private readonly LocalizationService _localization;
        private readonly IAudioPlayer _audioPlayer;
        private readonly Entity _building;
        private readonly IReadOnlyVariable<int> _gold;
        private readonly StageProviderService _stages;
        private readonly TimerService _timer;
        private readonly IReadOnlyVariable<bool> _resting;
        private readonly IReadOnlyVariable<string> _result;
        private readonly GameResultService _gameResult;
        private readonly PlacementService _placement;
        private readonly RunBonusesSnapshot _bonuses;
        private readonly int _campaignLevelNumber;
        private readonly IPauseService _pause;
        private bool _exitOpen;
        private List<IDisposable> _subscriptions;
        private bool _resultSoundPlayed;

        public L7GameplayHudPresenter(L7GameplayHudView view, Entity building, WalletService wallet,
            StageProviderService stages, TimerService timer, GameplayStatesContext states, GameResultService result, IAudioPlayer audioPlayer, PlacementService placement,
            RunBonusesSnapshot bonuses, int campaignLevelNumber, IPauseService pause, LocalizationService localization)
        {
            _view = view;
            _localization = localization;
            _audioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));
            _building = building;
            _gold = wallet.GetCurrency(CurrencyTypes.Gold);
            _stages = stages;
            _timer = timer;
            _resting = states.IsResting;
            _gameResult = result;
            _result = result.Message;
            _placement = placement ?? throw new ArgumentNullException(nameof(placement));
            _bonuses = bonuses ?? throw new ArgumentNullException(nameof(bonuses));
            _campaignLevelNumber = campaignLevelNumber;
            _pause = pause;
        }

        public void Initialize()
        {
            if (_subscriptions != null)
                return;

            _subscriptions = new List<IDisposable>();

            int multiplier = _campaignLevelNumber == 0 ? 0 : LevelsListConfig.GetCampaignEnemyMultiplier(_campaignLevelNumber);
            _view.ShowCampaignLevel(_campaignLevelNumber, multiplier);
            _view.ValidateResultReferences(_stages.StagesCount);
            _view.InitializeBonusesAndRetry();
            _view.InitializeResultActions();
            _view.InitializeExit();
            _view.ExitRequested += OnExitRequested;
            _view.ContinueRequested += OnContinueRequested;
            _view.ConfirmExitRequested += OnConfirmExitRequested;
            _view.InitializePlacement(_placement.GetCost(PlacementType.Mine), _placement.GetCost(PlacementType.Puddle),
                _placement.GetCost(PlacementType.Turret));
            _view.PlacementSelected += OnPlacementSelected;
            _view.ResultRetryRequested += OnResultRetryRequested;
            _view.ResultRestartRequested += OnResultRestartRequested;
            _view.ResultNextRequested += OnResultNextRequested;
            _view.ResultExitRequested += OnResultExitRequested;
            _subscriptions.Add(_building.CurrentHealth.Subscribe((_, _) => RenderHealth()));
            _subscriptions.Add(_building.MaxHealth.Subscribe((_, _) => RenderHealth()));
            _subscriptions.Add(_gold.Subscribe((_, value) => _view.ShowGold(value)));
            _subscriptions.Add(_stages.CurrentStageNumber.Subscribe((_, value) => _view.ShowWave(value, _stages.StagesCount)));
            _subscriptions.Add(_timer.CurrentTime.Subscribe((_, value) => _view.ShowRestTime(value)));
            _subscriptions.Add(_resting.Subscribe((_, value) => _view.SetRestVisible(value)));
            _subscriptions.Add(_result.Subscribe(OnResultChanged));
            _subscriptions.Add(_gameResult.SaveState.Subscribe((_, value) => RenderSaveState(value)));
            _subscriptions.Add(_placement.Selected.Subscribe((_, value) => _view.ShowSelection(value)));

            _view.ShowSelection(_placement.Selected.Value);
            RenderBonuses();
            RenderHealth();
            _view.ShowGold(_gold.Value);
            _view.ShowWave(_stages.CurrentStageNumber.Value, _stages.StagesCount);
            _view.ShowRestTime(_timer.CurrentTime.Value);
            _view.SetRestVisible(_resting.Value);
            RenderResult(_result.Value);
            RenderSaveState(_gameResult.SaveState.Value);
        }

        public void Dispose()
        {
            if (_subscriptions == null)
            {
                return;
            }

            foreach (IDisposable subscription in _subscriptions)
            {
                subscription.Dispose();
            }

            _view.PlacementSelected -= OnPlacementSelected;
            _view.ResultRetryRequested -= OnResultRetryRequested;
            _view.ResultRestartRequested -= OnResultRestartRequested;
            _view.ResultNextRequested -= OnResultNextRequested;
            _view.ResultExitRequested -= OnResultExitRequested;
            _view.DisposeResultActions();
            _view.DisposeBonusesAndRetry();
            _view.ExitRequested -= OnExitRequested;
            _view.ContinueRequested -= OnContinueRequested;
            _view.ConfirmExitRequested -= OnConfirmExitRequested;
            _view.DisposeExit();
            _view.DisposePlacement();

            _subscriptions = null;
        }

        private void OnPlacementSelected(PlacementType type)
        {
            if (_pause.IsPaused == false)
                _placement.Select(type);
        }

        private bool CanOpenExit()
            => _gameResult.CanLeaveRun && _pause.IsPaused == false && _building.CurrentHealth.Value > 0
                && (_stages.HasNextStage() || _stages.CurrentStageResult.Value != StageResults.Completed);

        private void OnExitRequested()
        {
            if (_exitOpen || CanOpenExit() == false)
                return;

            _pause.Pause();
            _exitOpen = true;
            _view.SetExitEnabled(false);
            _view.ShowExitConfirmation(true, true, true, string.Empty, _localization.Text("Выйти", "Leave"));
            PlayClick();
        }

        private void OnContinueRequested()
        {
            if (_exitOpen == false || _gameResult.CanLeaveRun == false)
                return;

            _exitOpen = false;
            _view.ShowExitConfirmation(false, false, false, string.Empty, _localization.Text("Выйти", "Leave"));
            _pause.Unpause();
            _view.SetExitEnabled(true);
            PlayClick();
        }

        private void OnConfirmExitRequested()
        {
            if (_exitOpen == false)
                return;

            if (_gameResult.IsLeaving)
            {
                if (_gameResult.SaveState.Value != ResultSaveState.Failed)
                    return;

                PlayClick();
                _gameResult.TryRetrySave();
                return;
            }

            if (_gameResult.TryLeaveRun())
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

        private void OnResultRetryRequested()
        {
            if (_gameResult.SaveState.Value != ResultSaveState.Failed)
                return;

            try
            {
                _audioPlayer.PlayButtonClick();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            _gameResult.TryRetrySave();
        }

        private void OnResultRestartRequested()
        {
            if (_gameResult.TryRestartRun())
                OnResultActionAccepted();
        }

        private void OnResultNextRequested()
        {
            if (_gameResult.TryStartNextLevel())
                OnResultActionAccepted();
        }

        private void OnResultExitRequested()
        {
            if (_gameResult.TryExitResult())
                OnResultActionAccepted();
        }

        private void OnResultActionAccepted()
        {
            RenderSaveState(_gameResult.SaveState.Value);
            PlayClick();
        }

        private void OnResultChanged(string oldValue, string newValue)
        {
            if (_resultSoundPlayed == false && (newValue == GameResultService.VictoryMessage || newValue == GameResultService.DefeatMessage))
            {
                _resultSoundPlayed = true;

                try
                {
                    _audioPlayer.PlayResult(newValue == GameResultService.VictoryMessage);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }

            RenderResult(newValue);
            RenderSaveState(_gameResult.SaveState.Value);
        }

        private void RenderBonuses()
        {
            RenderBonus(_view.WaveHealBonus, PermanentUpgradeType.WaveHeal, _localization.Text("Восстановление", "Restoration"), false);
            RenderBonus(_view.FirstEnemiesBonus, PermanentUpgradeType.FirstEnemiesDamage, _localization.Text("Первый удар", "First strike"), false);
            RenderBonus(_view.ClickDamageBonus, PermanentUpgradeType.ClickDamage, _localization.Text("Усиление взрыва", "Blast boost"), true);
        }

        private void RenderBonus(RunBonusView view, PermanentUpgradeType type, string title, bool positive)
        {
            int stock = _bonuses.GetCharges(type);
            bool active = _bonuses.IsActive(type);
            float percent = _bonuses.GetPercent(type);
            string prefix = positive ? "+" : string.Empty;
            string status = active ? _localization.Text("АКТИВЕН", "ACTIVE") : _localization.Text("НЕТ ЗАРЯДОВ", "NO CHARGES");
            view.Show(stock.ToString(), status, $"{title} {prefix}{percent:0.##}%", active);
        }

        private void RenderSaveState(ResultSaveState state)
        {
            if (_gameResult.IsLeaving)
            {
                bool failed = state == ResultSaveState.Failed;
                string exitStatus = state switch
                {
                    ResultSaveState.Failed => _localization.Text("Не удалось сохранить расходы. Повторите сохранение.", "Could not save spending. Retry saving."),
                    ResultSaveState.Saved => _localization.Text("Возврат к выбору уровня…", "Returning to level selection…"),
                    _ => _localization.Text("Сохранение расходов…", "Saving spending…")
                };
                _view.ShowExitConfirmation(true, false, failed, exitStatus,
                    failed ? _localization.Text("Повторить сохранение", "Retry save") : _localization.Text("Выйти", "Leave"));
                return;
            }
            bool isResult = _result.Value == GameResultService.VictoryMessage || _result.Value == GameResultService.DefeatMessage;
            string status = isResult ? state switch
            {
                ResultSaveState.Saving => _localization.Text("Сохранение результата…", "Saving result…"),
                ResultSaveState.Failed => _localization.Text("Не удалось сохранить результат. Награды и заряды уже учтены в текущем сеансе.", "Could not save the result. Rewards and charges have already been applied in this session."),
                ResultSaveState.Saved => string.Empty,
                _ => string.Empty
            } : string.Empty;
            _view.ShowSaveStatus(status, isResult && state == ResultSaveState.Failed);
            _view.ShowResultActions(isResult, _gameResult.CanChooseResultAction, _gameResult.CanStartNextLevel);
        }

        private void RenderResult(string message)
        {
            _view.SetExitEnabled(string.IsNullOrEmpty(message) && _gameResult.CanLeaveRun && _exitOpen == false);
            _view.SetBonusPanelVisible(string.IsNullOrEmpty(message));
            if (message == GameResultService.VictoryMessage || message == GameResultService.DefeatMessage)
            {
                bool won = message == GameResultService.VictoryMessage;
                int completedWaves = _gameResult.CompletedWaves;
                string progress = _localization.Text($"{completedWaves} из {_stages.StagesCount} волн", $"{completedWaves} of {_stages.StagesCount} waves");
                string description = won ? _localization.Text("Башня устояла. Все волны отражены!", "The tower survived. All waves defeated!") : _localization.Text("Башня уничтожена. Попробуй снова!", "The tower was destroyed. Try again!");
                string gold = won ? $"+{_gameResult.AwardedGold}" : string.Empty;
                string diamonds = won ? $"+{_gameResult.AwardedDiamonds}" : string.Empty;
                _view.ShowResult(won ? _localization.Text("ПОБЕДА", "VICTORY") : _localization.Text("ПОРАЖЕНИЕ", "DEFEAT"), won, description, progress, completedWaves, gold, diamonds);
                return;
            }

            string title = message switch
            {
                GameResultService.ErrorMessage => _localization.Text("Ошибка игры. Бой остановлен.", "Game error. Battle stopped."),
                _ => string.IsNullOrEmpty(message) ? string.Empty : _localization.Text("Ошибка. Бой остановлен.", "Error. Battle stopped.")
            };
            _view.ShowResult(title, false, string.Empty, string.Empty, 0, string.Empty, string.Empty);
        }

        private void RenderHealth() => _view.ShowHealth(_building.CurrentHealth.Value, _building.MaxHealth.Value);
    }
}
