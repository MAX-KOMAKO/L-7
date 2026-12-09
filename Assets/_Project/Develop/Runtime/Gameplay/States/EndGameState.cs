using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public abstract class EndGameState : State
    {
        private readonly IInputService _inputService;

        private readonly IPauseService _pause;

        protected EndGameState(IPauseService pause)
        {
            _pause = pause;
        }

        protected EndGameState(IInputService inputService)
        {
            _inputService = inputService;
        }

        public override void Enter()
        {
            base.Enter();

            if (_pause != null)
            {
                _pause.Pause();
            }
            else
            {
                _inputService.IsEnabled = false;
            }
        }

        public override void Exit()
        {
            base.Exit();

            if (_pause != null)
            {
                _pause.Unpause();
            }
            else
            {
                _inputService.IsEnabled = true;
            }
        }
    }
}
