using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Puddles
{
    public class PuddleDamageSystem : IInitializableSystem, IUpdatableSystem, IDisposableSystem
    {
        private readonly AreaTargetsFinder _targetsFinder;
        private readonly List<Entity> _targets = new();
        private readonly Func<Entity, bool> _targetFilter;

        private Entity _source;
        private Transform _transform;
        private IReadOnlyVariable<bool> _isActive;
        private IReadOnlyVariable<float> _interval;
        private IReadOnlyVariable<float> _damage;
        private IReadOnlyVariable<float> _radius;
        private LayerMask _mask;
        private IDisposable _activeSubscription;
        private double _elapsed;

        public PuddleDamageSystem(AreaTargetsFinder targetsFinder)
        {
            _targetsFinder = targetsFinder ?? throw new ArgumentNullException(nameof(targetsFinder));
            _targetFilter = IsEnemyTarget;
        }

        public void OnInit(Entity entity)
        {
            _source = entity ?? throw new ArgumentNullException(nameof(entity));
            _transform = entity.Transform;
            _isActive = entity.IsPuddleActive;
            _interval = entity.PuddleDamageInterval;
            _damage = entity.AreaDamage;
            _radius = entity.AreaDamageRadius;
            _mask = entity.AreaDamageMask;

            if (_transform == null || _isActive == null || _interval == null || _damage == null
                || _radius == null || entity.Team == null)
                throw new InvalidOperationException("Puddle has unassigned component values.");

            _elapsed = 0;
            _activeSubscription = _isActive.Subscribe(OnActiveChanged);
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isActive.Value == false)
                return;

            float interval = _interval.Value;

            _elapsed += deltaTime;

            if (_elapsed < interval)
                return;

            _elapsed %= interval;
            ApplyDamage();
        }

        public void OnDispose()
        {
            _activeSubscription?.Dispose();
            _activeSubscription = null;
            _targets.Clear();
        }

        private void OnActiveChanged(bool oldValue, bool newValue) => _elapsed = 0;

        private void ApplyDamage()
        {
            float damage = _damage.Value;
            float radius = _radius.Value;

            if (_transform == null)
                throw new InvalidOperationException("Puddle transform is missing.");

            try
            {
                _targetsFinder.FindTargets(_source, _transform.position, radius, _mask, _targets, _targetFilter);

                for (int index = 0; index < _targets.Count && _isActive.Value; index++)
                {
                    Entity target = _targets[index];

                    if (_targetsFinder.IsValidTarget(_source, target, _targetFilter))
                        EntitiesHelper.TryTakeDamageFrom(_source, target, damage);
                }
            }
            finally
            {
                _targets.Clear();
            }
        }

        private static bool IsEnemyTarget(Entity target) => target.TryGetTeam(out ReactiveVariable<Teams> team) && team.Value == Teams.Enemies;
    }
}
