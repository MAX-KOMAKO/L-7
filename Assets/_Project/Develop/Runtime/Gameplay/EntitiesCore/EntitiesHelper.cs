using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore
{
    public class EntitiesHelper
    {
        public static bool IsRegistered(Entity entity, EntitiesLifeContext entitiesLifeContext)
        {
            if (entity == null || entity.IsInit == false)
                return false;

            IReadOnlyList<Entity> entities = entitiesLifeContext.Entities;

            for (int index = 0; index < entities.Count; index++)
            {
                if (entities[index] == entity)
                    return true;
            }

            return false;
        }

        public static bool IsDamageableTarget(Entity source, Entity target, EntitiesLifeContext entitiesLifeContext)
        {
            if (IsRegistered(source, entitiesLifeContext) == false)
                return false;

            return IsDamageableTargetFromRegisteredSource(source, target, entitiesLifeContext);
        }

        internal static bool IsDamageableTargetFromRegisteredSource(Entity source, Entity target, EntitiesLifeContext entitiesLifeContext)
        {
            if (source == target || IsRegistered(target, entitiesLifeContext) == false)
                return false;

            if (source.TryGetTeam(out var sourceTeam) == false || sourceTeam == null
                || target.TryGetTeam(out var targetTeam) == false || targetTeam == null
                || sourceTeam.Value == targetTeam.Value)
                return false;

            if (target.TryGetCurrentHealth(out var health) == false || health == null || (health.Value > 0) == false)
                return false;

            if (target.TryGetIsDead(out var isDead) && (isDead == null || isDead.Value))
                return false;

            return target.TryGetTakeDamageRequest(out var request) && request != null
                && target.TryGetCanApplyDamage(out var permission) && permission != null
                && permission.Evaluate();
        }

        public static bool TryGetHorizontalOffset(Entity source, Entity target, out Vector3 offset)
        {
            offset = Vector3.zero;

            if (source == null || target == null
                || source.TryGetTransform(out Transform sourceTransform) == false || sourceTransform == null
                || target.TryGetTransform(out Transform targetTransform) == false || targetTransform == null)
                return false;

            offset = targetTransform.position - sourceTransform.position;
            offset.y = 0;
            return true;
        }

        public static bool TryTakeDamageFrom(Entity source, Entity damageable, float damage)
        {
            if (damageable.TryGetTakeDamageRequest(out ReactiveEvent<float> takeDamageRequest) == false)
                return false;

            if (source.TryGetTeam(out ReactiveVariable<Teams> sourceTeam)
                && damageable.TryGetTeam(out ReactiveVariable<Teams> damageableTeam))
            {
                if (sourceTeam.Value == damageableTeam.Value)
                    return false;
            }

            takeDamageRequest.Invoke(damage);
            return true;
        }
    }
}
