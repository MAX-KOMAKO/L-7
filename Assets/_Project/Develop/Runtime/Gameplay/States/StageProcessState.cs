using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using UnityEngine;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class StageProcessState : State, IUpdatableState
    {
        private readonly StageProviderService _stageProviderService;

        private readonly BuildingHolderService _building;
        private readonly IInputService _input;

        public StageProcessState(StageProviderService stageProviderService, BuildingHolderService building = null, IInputService input = null)
        {
            _stageProviderService = stageProviderService;
            _building = building;
            _input = input;
        }

        public override void Enter()
        {
            base.Enter();

            _stageProviderService.SwitchToNext();
            _stageProviderService.StartCurrent();
        }

        public void Update(float deltaTime)
        {
            _stageProviderService.UpdateCurrent(deltaTime);

            if (_input != null && _input.TryGetActionPoint(out Vector3 point))
            {
                _building.Building.AreaDamageRequest.Invoke(point);
            }
        }

        public override void Exit()
        {
            base.Exit();

            _stageProviderService.CleanupCurrent();
        }
    }
}
