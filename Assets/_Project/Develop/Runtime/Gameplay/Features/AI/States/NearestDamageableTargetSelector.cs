using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class NearestDamageableTargetSelector : ITargetSelector
    {
        private readonly Entity _source;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly Func<Entity, bool> _targetFilter;

        public NearestDamageableTargetSelector(
            Entity source, EntitiesLifeContext entitiesLifeContext, Func<Entity, bool> targetFilter = null)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _entitiesLifeContext = entitiesLifeContext ?? throw new ArgumentNullException(nameof(entitiesLifeContext));
            _targetFilter = targetFilter;
        }

        public Entity SelectTargetFrom(IEnumerable<Entity> targets)
        {
            if (targets == null)
                throw new ArgumentNullException(nameof(targets));

            if (EntitiesHelper.IsRegistered(_source, _entitiesLifeContext) == false
                || _source.TryGetTransform(out Transform sourceTransform) == false || sourceTransform == null)
                return null;

            Entity closestTarget = null;
            float minSqrDistance = float.PositiveInfinity;
            Vector3 sourcePosition = sourceTransform.position;

            foreach (Entity target in targets)
            {
                if (EntitiesHelper.IsDamageableTargetFromRegisteredSource(_source, target, _entitiesLifeContext) == false
                    || (_targetFilter != null && _targetFilter.Invoke(target) == false)
                    || target.TryGetTransform(out Transform targetTransform) == false || targetTransform == null)
                    continue;

                float sqrDistance = (sourcePosition - targetTransform.position).sqrMagnitude;

                if (sqrDistance < minSqrDistance)
                {
                    minSqrDistance = sqrDistance;
                    closestTarget = target;
                }
            }

            return closestTarget;
        }
    }
}
