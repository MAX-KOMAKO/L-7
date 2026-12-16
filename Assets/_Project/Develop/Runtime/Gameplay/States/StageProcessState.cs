using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.LifeCycle;
using Assets._Project.Develop.Runtime.Gameplay.Features.Puddles;
using Assets._Project.Develop.Runtime.Gameplay.Features.PermanentUpgrades;
using System;
using UnityEngine;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class StageProcessState : State, IUpdatableState
    {
        private readonly StageProviderService _stageProviderService;

        private readonly BuildingHolderService _building;
        private readonly IInputService _input;
        private readonly EntitiesLifeContext _life;
        private readonly WaveStartHealEffect _healEffect;

        public StageProcessState(StageProviderService stageProviderService, BuildingHolderService building = null, IInputService input = null, EntitiesLifeContext life = null, WaveStartHealEffect healEffect = null)
        {
            _stageProviderService = stageProviderService;
            _building = building;
            _input = input;
            _life = life;
            _healEffect = healEffect;
        }

        public override void Enter()
        {
            base.Enter();

            _stageProviderService.SwitchToNext();
            _healEffect?.Apply(_building.Building);
            ActivatePuddles();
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

            try
            {
                _stageProviderService.CleanupCurrent();
            }
            finally
            {
                if (_life != null)
                    CleanupWaveScoped(_life);
            }
        }

        internal static void CleanupWaveScoped(EntitiesLifeContext life)
        {
            foreach (Entity entity in life.Entities)
            {
                if (entity.HasComponent<IsWaveScoped>() == false)
                    continue;

                try
                {
                    if (entity.TryGetIsPuddleActive(out var active))
                        active.Value = false;
                    else if (entity.TryGetIsDead(out var dead))
                        dead.Value = true;
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
                finally
                {
                    life.Release(entity);
                }
            }
        }

        private void ActivatePuddles()
        {
            if (_life == null)
                return;

            foreach (Entity entity in _life.Entities)
                if (entity.HasComponent<IsWaveScoped>() && entity.TryGetIsPuddleActive(out var active))
                    active.Value = true;
        }
    }
}
