using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Shoot
{
    internal class TargetedShootSystem : IInitializableSystem, IDisposableSystem
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly ProjectileConfig _projectileConfig;
        private readonly Func<Entity, bool> _targetFilter;
        private readonly TargetedAttackCondition _attackCondition;

        private Entity _entity;
        private IReadOnlyVariable<float> _damage;
        private Transform _shootPoint;
        private IDisposable _attackDelayEndDisposable;

        public TargetedShootSystem(EntitiesFactory entitiesFactory, ProjectileConfig projectileConfig,
            Func<Entity, bool> targetFilter, TargetedAttackCondition attackCondition)
        {
            _entitiesFactory = entitiesFactory ?? throw new ArgumentNullException(nameof(entitiesFactory));
            _projectileConfig = projectileConfig ?? throw new ArgumentNullException(nameof(projectileConfig));
            _targetFilter = targetFilter ?? throw new ArgumentNullException(nameof(targetFilter));
            _attackCondition = attackCondition ?? throw new ArgumentNullException(nameof(attackCondition));
        }

        public void OnInit(Entity entity)
        {
            _entity = entity;
            _damage = entity.InstantAttackDamage;
            _shootPoint = entity.ShootPoint;

            if (_shootPoint == null)
                throw new InvalidOperationException("Targeted shooting requires an assigned shoot point.");

            _attackDelayEndDisposable = entity.AttackDelayEndEvent.Subscribe(OnAttackDelayEnd);
        }

        public void OnDispose() => _attackDelayEndDisposable.Dispose();

        private void OnAttackDelayEnd()
        {
            if (_attackCondition.TryGetDirection(out Vector3 direction) == false)
                return;

            _entitiesFactory.CreateExplosiveProjectileFromValidatedConfig(_shootPoint.position, direction, _damage.Value,
                _entity, _projectileConfig, _targetFilter);
        }
    }
}
