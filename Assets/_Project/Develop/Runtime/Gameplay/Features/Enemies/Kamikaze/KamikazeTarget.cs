using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using System.Linq;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze
{
    internal static class KamikazeTarget
    {
        internal static bool IsAvailable(Entity target, EntitiesLifeContext entitiesLifeContext)
            => target != null
                && target.IsInit
                && entitiesLifeContext.Entities.Contains(target)
                && target.HasComponent<IsBuilding>()
                && target.TryGetTransform(out Transform transform) && transform != null
                && target.TryGetCurrentHealth(out var health) && health != null && health.Value > 0
                && target.TryGetCanApplyDamage(out var permission) && permission != null && permission.Evaluate()
                && target.TryGetTakeDamageRequest(out var request) && request != null;

        internal static bool TryGetOffset(
            Entity source, Entity target, Entity building, EntitiesLifeContext entitiesLifeContext, out Vector3 offset)
        {
            offset = Vector3.zero;

            if (target == source || target != building || IsAvailable(target, entitiesLifeContext) == false
                || target.TryGetTeam(out var team) == false || team == null || team.Value == source.Team.Value)
            {
                return false;
            }

            offset = target.Transform.position - source.Transform.position;
            offset.y = 0;
            return true;
        }

        internal static bool IsInRange(Vector3 offset, float distance)
            => offset.sqrMagnitude <= distance * distance;
    }
}
