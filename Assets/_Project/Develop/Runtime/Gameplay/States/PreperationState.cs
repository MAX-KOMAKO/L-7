using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Mines;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class PreperationState : State, IUpdatableState
    {
        private readonly PreperationTriggerService _preperationTriggerService;

        private readonly TimerService _timer;
        private readonly IInputService _input;
        private readonly MinePlacementService _placement;
        private readonly ReactiveVariable<bool> _isResting;

        public PreperationState(TimerService timer, IInputService input, MinePlacementService placement, ReactiveVariable<bool> isResting)
        {
            _timer = timer;
            _input = input;
            _placement = placement;
            _isResting = isResting;
        }

        public PreperationState(PreperationTriggerService preperationTriggerService)
        {
            _preperationTriggerService = preperationTriggerService;
        }

        public override void Enter()
        {
            base.Enter();

            if (_timer != null)
            {
                _timer.Restart();
                _isResting.Value = true;
                return;
            }

            Vector3 nextStageTriggerPosition = Vector3.zero + Vector3.forward * 4;
            _preperationTriggerService.Create(nextStageTriggerPosition);
        }

        public void Update(float deltaTime)
        {
            if (_timer == null)
            {
                _preperationTriggerService.Update(deltaTime);
            }
            else if (_input.TryGetActionPoint(out Vector3 point) && _placement.TryPlace(point))
            {
                AudioManager.Instance?.PlayMinePlaced();
            }
        }

        public override void Exit()
        {
            base.Exit();

            if (_timer == null)
            {
                _preperationTriggerService.Cleanup();
            }
            else
            {
                _timer.Stop();
                _isResting.Value = false;
            }
        }
    }
}
