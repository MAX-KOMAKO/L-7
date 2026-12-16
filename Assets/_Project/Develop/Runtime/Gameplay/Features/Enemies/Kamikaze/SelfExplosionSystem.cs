using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze
{
    public class SelfExplosionSystem : IInitializableSystem, IDisposableSystem
    {
        private readonly EntitiesLifeContext _entitiesLifeContext;

        private Entity _source;
        private ReactiveVariable<Entity> _currentTarget;
        private ReactiveVariable<bool> _isDetonated;
        private ReactiveVariable<bool> _isDead;
        private ReactiveVariable<float> _health;
        private ReactiveVariable<float> _distance;
        private ReactiveVariable<float> _damage;
        private IDisposable _subscription;

        public SelfExplosionSystem(EntitiesLifeContext entitiesLifeContext)
        {
            _entitiesLifeContext = entitiesLifeContext ?? throw new ArgumentNullException(nameof(entitiesLifeContext));
        }

        public void OnInit(Entity entity)
        {
            _source = entity;
            _currentTarget = entity.CurrentTarget;
            _isDetonated = entity.IsDetonated;
            _isDead = entity.IsDead;
            _health = entity.CurrentHealth;
            _distance = entity.SelfExplosionDistance;
            _damage = entity.SelfExplosionDamage;
            _subscription = entity.SelfExplosionRequest.Subscribe(OnExplosionRequest);
        }

        public void OnDispose()
        {
            _subscription.Dispose();
            _source = null;
        }

        private void OnExplosionRequest()
        {
            Entity source = _source;

            if (source == null || source.IsInit == false || _isDetonated.Value || _isDead.Value || (_health.Value > 0) == false)
            {
                return;
            }

            float distance = _distance.Value;
            float damage = _damage.Value;

            Entity target = _currentTarget.Value;

            if (EnemyAttackTarget.IsAvailable(source, target, _entitiesLifeContext) == false
                || EnemyAttackTarget.TryGetOffset(source, target, out Vector3 offset) == false
                || EnemyAttackTarget.IsInRange(offset, distance) == false)
            {
                return;
            }

            _isDetonated.Value = true;
            EntitiesHelper.TryTakeDamageFrom(source, target, damage);
        }
    }
}
