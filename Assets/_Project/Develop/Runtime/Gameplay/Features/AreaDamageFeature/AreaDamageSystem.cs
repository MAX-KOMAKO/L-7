using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature
{
    public class AreaDamageSystem : IInitializableSystem, IDisposableSystem
    {
        private readonly AreaTargetsFinder _targetsFinder;
        private readonly Func<Entity, bool> _targetFilter;
        private readonly List<Entity> _targets = new();

        private Entity _source;
        private ReactiveVariable<float> _damage;
        private ReactiveVariable<float> _radius;
        private LayerMask _mask;
        private ReactiveEvent<Vector3> _performed;
        private IDisposable _requestSubscription;
        private bool _isProcessing;

        public AreaDamageSystem(AreaTargetsFinder targetsFinder, Func<Entity, bool> targetFilter = null)
        {
            _targetsFinder = targetsFinder ?? throw new ArgumentNullException(nameof(targetsFinder));
            _targetFilter = targetFilter;
        }

        public void OnInit(Entity entity)
        {
            if (_requestSubscription != null || _isProcessing)
            {
                throw new InvalidOperationException("Area damage system is already active.");
            }

            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            if (entity.AreaDamage == null || entity.AreaDamageRadius == null || entity.AreaDamageRequest == null
                || entity.Team == null)
            {
                throw new InvalidOperationException("Area damage source has an unassigned component value.");
            }

            _performed = entity.AreaDamagePerformed;

            if (_performed == null)
                throw new InvalidOperationException("Area damage performed event is unassigned.");

            _source = entity;
            _damage = entity.AreaDamage;
            _radius = entity.AreaDamageRadius;
            _mask = entity.AreaDamageMask;
            _requestSubscription = entity.AreaDamageRequest.Subscribe(OnDamageRequest);
        }

        public void OnDispose()
        {
            _requestSubscription?.Dispose();
            _requestSubscription = null;
            _targets.Clear();
            _source = null;
            _damage = null;
            _radius = null;
            _performed = null;
        }

        private void OnDamageRequest(Vector3 center)
        {
            if (_isProcessing)
            {
                throw new InvalidOperationException("The same area damage system cannot process a nested request.");
            }

            if (_source == null
                || (_source.TryGetCurrentHealth(out var health) && (health == null || (health.Value > 0) == false))
                || (_source.TryGetIsDead(out var isDead) && (isDead == null || isDead.Value)))
            {
                return;
            }

            float damage = _damage.Value;

            if (float.IsFinite(damage) == false || damage < 0)
            {
                throw new InvalidOperationException("Area damage must be finite and non-negative.");
            }

            Entity source = _source;
            _isProcessing = true;

            try
            {
                _targetsFinder.FindTargets(source, center, _radius.Value, _mask, _targets, _targetFilter);

                for (int index = 0; index < _targets.Count; index++)
                {
                    Entity target = _targets[index];

                    if (_targetsFinder.IsValidTarget(source, target, _targetFilter))
                    {
                        EntitiesHelper.TryTakeDamageFrom(source, target, damage);
                    }
                }

                _performed.Invoke(center);
            }
            finally
            {
                _targets.Clear();
                _isProcessing = false;
            }
        }
    }
}
