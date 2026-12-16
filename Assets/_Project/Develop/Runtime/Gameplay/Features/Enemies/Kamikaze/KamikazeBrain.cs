using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI.States;
using System;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze
{
    public class KamikazeBrain : IBrain
    {
        private readonly Entity _entity;
        private readonly ITargetSelector _targetSelector;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly ReactiveVariable<Entity> _currentTarget;
        private readonly ReactiveVariable<Vector3> _moveDirection;
        private readonly ReactiveVariable<Vector3> _rotationDirection;
        private readonly ReactiveVariable<float> _explosionDistance;
        private readonly ReactiveEvent _explosionRequest;
        private readonly ICompositeCondition _canMove;

        private bool _isEnabled;

        public KamikazeBrain(Entity entity, ITargetSelector targetSelector, EntitiesLifeContext entitiesLifeContext)
        {
            _entity = entity ?? throw new ArgumentNullException(nameof(entity));
            _targetSelector = targetSelector ?? throw new ArgumentNullException(nameof(targetSelector));
            _entitiesLifeContext = entitiesLifeContext ?? throw new ArgumentNullException(nameof(entitiesLifeContext));
            _currentTarget = entity.CurrentTarget;
            _moveDirection = entity.MoveDirection;
            _rotationDirection = entity.RotationDirection;
            _explosionDistance = entity.SelfExplosionDistance;
            _explosionRequest = entity.SelfExplosionRequest;
            _canMove = entity.CanMove;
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

            Entity target = _targetSelector.SelectTargetFrom(_entitiesLifeContext.Entities);
            _currentTarget.Value = target;

            if (_canMove.Evaluate() == false || EnemyAttackTarget.TryGetOffset(_entity, target, out Vector3 offset) == false)
            {
                ClearDirections();
                return;
            }

            if (EnemyAttackTarget.IsInRange(offset, _explosionDistance.Value))
            {
                ClearDirections();
                _explosionRequest.Invoke();
                return;
            }

            _moveDirection.Value = offset;
            _rotationDirection.Value = offset;
        }

        public void Dispose() => Disable();

        private void ClearDirections()
        {
            _moveDirection.Value = Vector3.zero;
            _rotationDirection.Value = Vector3.zero;
        }
    }
}
