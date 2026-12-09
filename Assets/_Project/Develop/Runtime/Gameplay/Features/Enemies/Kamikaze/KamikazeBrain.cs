using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze
{
    public class KamikazeBrain : IBrain
    {
        private readonly Entity _entity;
        private readonly BuildingHolderService _buildingHolder;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly ReactiveVariable<Entity> _currentTarget;
        private readonly ReactiveVariable<Vector3> _moveDirection;
        private readonly ReactiveVariable<Vector3> _rotationDirection;
        private readonly ReactiveVariable<float> _explosionDistance;
        private readonly ReactiveEvent _explosionRequest;
        private readonly ICompositeCondition _canMove;

        private bool _isEnabled;

        public KamikazeBrain(Entity entity, BuildingHolderService buildingHolder, EntitiesLifeContext entitiesLifeContext)
        {
            _entity = entity;
            _buildingHolder = buildingHolder;
            _entitiesLifeContext = entitiesLifeContext;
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
            if (_isEnabled == false || _entity.IsInit == false || _canMove.Evaluate() == false
                || KamikazeTarget.TryGetOffset(
                    _entity, _currentTarget.Value, _buildingHolder.Building, _entitiesLifeContext, out Vector3 offset) == false)
            {
                ClearDirections();
                return;
            }

            if (KamikazeTarget.IsInRange(offset, _explosionDistance.Value))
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
