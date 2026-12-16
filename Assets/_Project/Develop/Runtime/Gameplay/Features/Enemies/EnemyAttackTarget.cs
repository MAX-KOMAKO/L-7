using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.Turrets;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies
{
    internal static class EnemyAttackTarget
    {
        internal static bool IsAllowedType(Entity target)
            => target.HasComponent<IsBuilding>() || target.HasComponent<IsTurret>();

        internal static bool IsAvailable(Entity source, Entity target, EntitiesLifeContext entitiesLifeContext)
            => EntitiesHelper.IsDamageableTarget(source, target, entitiesLifeContext) && IsAllowedType(target);

        internal static bool TryGetOffset(Entity source, Entity target, out Vector3 offset)
            => EntitiesHelper.TryGetHorizontalOffset(source, target, out offset);

        internal static bool IsInRange(Vector3 offset, float distance)
            => offset.sqrMagnitude <= distance * distance;
    }
}
