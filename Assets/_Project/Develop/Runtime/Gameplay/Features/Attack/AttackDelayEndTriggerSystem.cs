using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack
{
    public class AttackDelayEndTriggerSystem : IInitializableSystem, IUpdatableSystem, IDisposableSystem
    {
        private ReactiveEvent _attackDelayEndEvent;
        private IReadOnlyVariable<float> _delay;
        private IReadOnlyVariable<float> _attackProcessCurrentTime;
        private IReadOnlyVariable<bool> _inAttackProcess;
        private bool _alreadyAttacked;
        private IDisposable _startAttackDisposable;

        public void OnInit(Entity entity)
        {
            _attackDelayEndEvent = entity.AttackDelayEndEvent;
            _delay = entity.AttackDelayTime;
            _attackProcessCurrentTime = entity.AttackProcessCurrentTime;
            _inAttackProcess = entity.InAttackProcess;
            _startAttackDisposable = entity.StartAttackEvent.Subscribe(OnStartAttack);
        }

        public void OnUpdate(float deltaTime)
        {
            if (_inAttackProcess.Value == false || _alreadyAttacked || _attackProcessCurrentTime.Value < _delay.Value)
                return;

            _alreadyAttacked = true;
            _attackDelayEndEvent.Invoke();
        }

        public void OnDispose() => _startAttackDisposable.Dispose();

        private void OnStartAttack() => _alreadyAttacked = false;
    }
}
