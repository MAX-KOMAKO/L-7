using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI.States;
using Assets._Project.Develop.Runtime.Gameplay.Features.Attack;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Shooter
{
    public class ShooterBrain : IBrain
    {
        private readonly Entity _entity;
        private readonly ITargetSelector _targetSelector;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly ReactiveVariable<Entity> _currentTarget;
        private readonly ReactiveVariable<Vector3> _moveDirection;
        private readonly ReactiveVariable<Vector3> _rotationDirection;
        private readonly IReadOnlyVariable<float> _attackDistance;
        private readonly IReadOnlyVariable<float> _attackTime;
        private readonly IReadOnlyVariable<float> _attackDelay;
        private readonly IReadOnlyVariable<bool> _inAttackProcess;
        private readonly ICompositeCondition _canMove;
        private readonly ICompositeCondition _canStartAttack;
        private readonly ReactiveEvent _startAttackRequest;

        private bool _isEnabled;

        public ShooterBrain(Entity entity, ITargetSelector targetSelector, EntitiesLifeContext entitiesLifeContext)
        {
            _entity = entity ?? throw new ArgumentNullException(nameof(entity));
            _targetSelector = targetSelector ?? throw new ArgumentNullException(nameof(targetSelector));
            _entitiesLifeContext = entitiesLifeContext ?? throw new ArgumentNullException(nameof(entitiesLifeContext));
            _currentTarget = entity.CurrentTarget;
            _moveDirection = entity.MoveDirection;
            _rotationDirection = entity.RotationDirection;
            _attackDistance = entity.AttackDistance;
            _attackTime = entity.AttackProcessCurrentTime;
            _attackDelay = entity.AttackDelayTime;
            _inAttackProcess = entity.InAttackProcess;
            _canMove = entity.CanMove;
            _canStartAttack = entity.CanStartAttack;
            _startAttackRequest = entity.StartAttackRequest;
        }

        public void Enable() => _isEnabled = true;

        public void Disable()
        {
            _isEnabled = false;
            ClearDirections();
        }

        public void Update(float deltaTime)
        {
            if (_isEnabled == false || _entity.IsInit == false || _canMove.Evaluate() == false)
            {
                ClearDirections();
                return;
            }

            bool isPreparing = _inAttackProcess.Value && _attackTime.Value < _attackDelay.Value;

            if (isPreparing == false)
                _currentTarget.Value = _targetSelector.SelectTargetFrom(_entitiesLifeContext.Entities);

            Entity target = _currentTarget.Value;

            if (EnemyAttackTarget.IsAvailable(_entity, target, _entitiesLifeContext) == false
                || EntitiesHelper.TryGetHorizontalOffset(_entity, target, out Vector3 offset) == false)
            {
                ClearDirections();
                return;
            }

            bool isInRange = offset.sqrMagnitude <= _attackDistance.Value * _attackDistance.Value;
            _rotationDirection.Value = offset;
            _moveDirection.Value = isPreparing || isInRange ? Vector3.zero : offset;

            if (isInRange && _canStartAttack.Evaluate())
                _startAttackRequest.Invoke();
        }

        public void Dispose() => Disable();

        private void ClearDirections()
        {
            _moveDirection.Value = Vector3.zero;
            _rotationDirection.Value = Vector3.zero;
        }
    }
}
