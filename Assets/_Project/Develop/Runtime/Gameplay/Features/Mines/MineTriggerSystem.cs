using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Mines
{
    public class MineTriggerSystem : IInitializableSystem, IUpdatableSystem
    {
        private readonly AreaTargetsFinder _targetsFinder;
        private readonly List<Entity> _targets = new();

        private Entity _mine;
        private Transform _transform;
        private ReactiveVariable<bool> _isDetonated;
        private ReactiveVariable<float> _triggerRadius;
        private LayerMask _mask;
        private ReactiveEvent<Vector3> _damageRequest;

        public MineTriggerSystem(AreaTargetsFinder targetsFinder)
        {
            _targetsFinder = targetsFinder;
        }

        public void OnInit(Entity entity)
        {
            _mine = entity;
            _transform = entity.Transform;
            _isDetonated = entity.IsDetonated;
            _triggerRadius = entity.MineTriggerRadius;
            _mask = entity.AreaDamageMask;
            _damageRequest = entity.AreaDamageRequest;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isDetonated.Value)
            {
                return;
            }

            Vector3 position = _transform.position;

            try
            {
                _targetsFinder.FindTargets(_mine, position, _triggerRadius.Value, _mask, _targets);

                if (_targets.Count == 0)
                {
                    return;
                }

                _isDetonated.Value = true;
                _damageRequest.Invoke(position);
            }
            finally
            {
                _targets.Clear();
            }
        }
    }
}
