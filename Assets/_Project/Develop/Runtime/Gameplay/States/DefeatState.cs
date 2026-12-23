using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class DefeatState : EndGameState, IUpdatableState
    {
        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private readonly GameResultService _result;
        private readonly StageProviderService _stages;
        private readonly PlayerStatsService _stats;
        private readonly GameplayRunExitService _exit;
        private readonly GameplayPopupService _popups;

        public DefeatState(IPauseService pause, GameResultService result, StageProviderService stages,
            PlayerStatsService stats, GameplayRunExitService exit, GameplayPopupService popups) : base(pause)
        {
            _result = result;
            _stages = stages;
            _stats = stats;
            _exit = exit;
            _popups = popups;
        }

        public DefeatState(
            IInputService inputService,
            SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer) : base(inputService)
        {
            _sceneSwitcherService = sceneSwitcherService;
            _coroutinesPerformer = coroutinesPerformer;
        }

        public override void Enter()
        {
            base.Enter();

            if (_result != null)
            {
                GameResult result = new(GameOutcome.Defeat, _stages.CompletedStagesCount, 0, 0);

                if (_exit.CanLeaveRun && _result.TryCommit(result, ValidateDefeat, _stats.AddDefeat))
                {
                    _exit.BeginResultSave();
                    _popups.OpenResultPopup();
                }

                return;
            }

            Debug.Log("ПОРАЖЕНИЕ!");
        }

        private void ValidateDefeat()
        {
            if (_stats.DefeatsCount.Value == int.MaxValue)
                throw new OverflowException("Defeat count exceeds profile limits.");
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
