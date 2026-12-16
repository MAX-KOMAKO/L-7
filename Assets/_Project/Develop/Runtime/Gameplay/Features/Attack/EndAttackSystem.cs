using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack
{
    public class EndAttackSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveEvent _endAttackEvent;
        private ReactiveVariable<bool> _inAttackProcess;
        private IReadOnlyVariable<float> _attackProcessInitialTime;
        private IReadOnlyVariable<float> _attackProcessCurrentTime;

        public void OnInit(Entity entity)
        {
            _endAttackEvent = entity.EndAttackEvent;
            _inAttackProcess = entity.InAttackProcess;
            _attackProcessInitialTime = entity.AttackProcessInitialTime;
            _attackProcessCurrentTime = entity.AttackProcessCurrentTime;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_inAttackProcess.Value == false || _attackProcessCurrentTime.Value < _attackProcessInitialTime.Value)
                return;

            _inAttackProcess.Value = false;
            _endAttackEvent.Invoke();
        }
    }
}
