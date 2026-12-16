using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Shoot
{
    public class ProjectileLifetimeSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<float> _remainingTime;
        private IReadOnlyVariable<bool> _isDead;

        public void OnInit(Entity entity)
        {
            _remainingTime = entity.ProjectileLifetimeRemaining;
            _isDead = entity.IsDead;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isDead.Value || _remainingTime.Value <= 0)
                return;

            _remainingTime.Value = Mathf.Max(0, _remainingTime.Value - deltaTime);
        }
    }
}
