using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class WinState : EndGameState, IUpdatableState
    {
        private readonly LevelsProgressionService _levelsProgressionService;
        private readonly GameplayInputArgs _gameplayInputArgs;
        private readonly PlayerDataProvider _playerDataProvider;
        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private readonly GameResultService _result;
        private readonly StageProviderService _stages;
        private readonly WalletService _wallet;
        private readonly PlayerStatsService _stats;
        private readonly GameplayRunExitService _exit;
        private readonly GameplayPopupService _popups;
        private readonly int _rewardGold;
        private readonly int _rewardDiamond;

        public WinState(IPauseService pause, GameResultService result, StageProviderService stages,
            WalletService wallet, PlayerStatsService stats, GameplayRunExitService exit, GameplayPopupService popups,
            int rewardGold, int rewardDiamond) : base(pause)
        {
            _result = result;
            _stages = stages;
            _wallet = wallet;
            _stats = stats;
            _exit = exit;
            _popups = popups;
            _rewardGold = rewardGold;
            _rewardDiamond = rewardDiamond;
        }

        public WinState(
            IInputService inputService,
            LevelsProgressionService levelsProgressionService,
            GameplayInputArgs gameplayInputArgs,
            PlayerDataProvider playerDataProvider,
            SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer) : base(inputService)
        {
            _levelsProgressionService = levelsProgressionService;
            _gameplayInputArgs = gameplayInputArgs;
            _playerDataProvider = playerDataProvider;
            _sceneSwitcherService = sceneSwitcherService;
            _coroutinesPerformer = coroutinesPerformer;
        }

        public override void Enter()
        {
            base.Enter();

            if (_result != null)
            {
                GameResult result = new(GameOutcome.Victory, _stages.CompletedStagesCount, _rewardGold, _rewardDiamond);

                if (_exit.CanLeaveRun && _result.TryCommit(result, ValidateVictory, ApplyVictory))
                {
                    _exit.BeginResultSave();
                    _popups.OpenResultPopup();
                }

                return;
            }

            Debug.Log("ПОБЕДА!");

            _levelsProgressionService.AddLevelToCompleted(_gameplayInputArgs.LevelNumber);

            _coroutinesPerformer.StartPerform(_playerDataProvider.SaveAsync());
        }

        private void ValidateVictory()
        {
            if (_stages.CompletedStagesCount != _stages.StagesCount)
                throw new InvalidOperationException("A victory requires all waves to be completed.");

            if (_stats.WinsCount.Value == int.MaxValue || _wallet.CanAdd(CurrencyTypes.Gold, _rewardGold) == false
                || _wallet.CanAdd(CurrencyTypes.Diamond, _rewardDiamond) == false)
                throw new OverflowException("Victory reward exceeds profile limits.");
        }

        private void ApplyVictory()
        {
            _wallet.Add(CurrencyTypes.Gold, _rewardGold);
            _wallet.Add(CurrencyTypes.Diamond, _rewardDiamond);
            _stats.AddWin();
        }

        public void Update(float deltaTime)
        {
            if (_result == null && Input.GetKeyDown(KeyCode.Q))
            {
                _coroutinesPerformer.StartPerform(_sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu));
            }
        }
    }
}
