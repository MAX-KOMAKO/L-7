using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Shoot
{
    internal class TargetedAttackCondition : ICondition
    {
        private readonly Entity _source;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly Func<Entity, bool> _targetFilter;
        private readonly IReadOnlyVariable<Entity> _currentTarget;
        private readonly IReadOnlyVariable<float> _attackDistance;
        private readonly IReadOnlyVariable<float> _health;
        private readonly IReadOnlyVariable<bool> _isDead;
        private readonly float _minimumAimDot;

        public TargetedAttackCondition(Entity source, EntitiesLifeContext entitiesLifeContext,
            Func<Entity, bool> targetFilter, float aimTolerance)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _entitiesLifeContext = entitiesLifeContext ?? throw new ArgumentNullException(nameof(entitiesLifeContext));
            _targetFilter = targetFilter ?? throw new ArgumentNullException(nameof(targetFilter));

            _currentTarget = source.CurrentTarget;
            _attackDistance = source.AttackDistance;
            _health = source.CurrentHealth;
            _isDead = source.IsDead;
            _minimumAimDot = Mathf.Cos(aimTolerance * Mathf.Deg2Rad);
        }

        public bool Evaluate() => TryGetDirection(out _);

        public bool TryGetDirection(out Vector3 direction)
        {
            direction = Vector3.zero;
            Entity target = _currentTarget.Value;

            if (_isDead.Value || (_health.Value > 0) == false
                || EntitiesHelper.IsDamageableTarget(_source, target, _entitiesLifeContext) == false
                || _targetFilter.Invoke(target) == false
                || EntitiesHelper.TryGetHorizontalOffset(_source, target, out Vector3 offset) == false)
                return false;

            float distance = _attackDistance.Value;

            if (offset == Vector3.zero || offset.sqrMagnitude > distance * distance)
                return false;

            if (_source.TryGetShootPoint(out Transform shootPoint) == false || shootPoint == null)
                return false;

            Vector3 forward = shootPoint.forward;
            forward.y = 0;

            Vector3 targetOffset = target.Transform.position - shootPoint.position;
            Vector3 horizontalTargetOffset = targetOffset;
            horizontalTargetOffset.y = 0;

            if (forward == Vector3.zero || horizontalTargetOffset == Vector3.zero
                || Vector3.Dot(forward.normalized, horizontalTargetOffset.normalized) < _minimumAimDot)
                return false;

            direction = targetOffset.normalized;
            return direction != Vector3.zero;
        }
    }
}
