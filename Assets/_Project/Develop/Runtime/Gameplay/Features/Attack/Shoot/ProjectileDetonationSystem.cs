using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature;
using Assets._Project.Develop.Runtime.Utilities;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Shoot
{
    public class ProjectileDetonationSystem : IInitializableSystem, IUpdatableSystem
    {
        private readonly CollidersRegistryService _collidersRegistry;
        private readonly AreaTargetsFinder _targetsFinder;
        private readonly Func<Entity, bool> _targetFilter;

        private Entity _entity;
        private Buffer<Collider> _contacts;
        private LayerMask _environmentMask;
        private Rigidbody _rigidbody;
        private ReactiveVariable<bool> _isDead;
        private ReactiveVariable<bool> _isDetonated;
        private IReadOnlyVariable<float> _remainingTime;
        private ReactiveEvent<Vector3> _areaDamageRequest;

        public ProjectileDetonationSystem(
            CollidersRegistryService collidersRegistry, AreaTargetsFinder targetsFinder, Func<Entity, bool> targetFilter)
        {
            _collidersRegistry = collidersRegistry ?? throw new ArgumentNullException(nameof(collidersRegistry));
            _targetsFinder = targetsFinder ?? throw new ArgumentNullException(nameof(targetsFinder));
            _targetFilter = targetFilter ?? throw new ArgumentNullException(nameof(targetFilter));
        }

        public void OnInit(Entity entity)
        {
            _entity = entity;
            _contacts = entity.ContactCollidersBuffer;
            _environmentMask = entity.DeathMask;
            _rigidbody = entity.Rigidbody;
            _isDead = entity.IsDead;
            _isDetonated = entity.IsDetonated;
            _remainingTime = entity.ProjectileLifetimeRemaining;
            _areaDamageRequest = entity.AreaDamageRequest;

            if (_rigidbody == null || entity.BodyCollider == null || entity.DisableCollidersOnDeath == null)
                throw new InvalidOperationException("Explosive projectile requires registered physics components.");

            foreach (Collider collider in entity.DisableCollidersOnDeath)
            {
                if (collider == null)
                    throw new InvalidOperationException("Explosive projectile has an unassigned death collider.");
            }
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isDead.Value || _isDetonated.Value || _remainingTime.Value <= 0)
                return;

            for (int index = 0; index < _contacts.Count; index++)
            {
                if (CanDetonateOn(_contacts.Items[index]))
                {
                    Detonate();
                    return;
                }
            }

            if (_contacts.Count == _contacts.Items.Length)
            {
                Debug.LogError("Буфер контактов взрывного снаряда заполнен. Снаряд освобождён без детонации.");
                _isDead.Value = true;
            }
        }

        private bool CanDetonateOn(Collider collider)
        {
            if (collider == null)
                return false;

            Entity target = _collidersRegistry.GetBy(collider);

            if (target != null)
                return _targetsFinder.IsValidTarget(_entity, target, _targetFilter);

            return (_environmentMask.value & (1 << collider.gameObject.layer)) != 0;
        }

        private void Detonate()
        {
            _isDetonated.Value = true;
            _areaDamageRequest.Invoke(_rigidbody.position);
        }
    }
}
