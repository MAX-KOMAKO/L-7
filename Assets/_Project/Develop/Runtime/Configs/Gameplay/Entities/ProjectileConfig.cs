using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Entities/NewProjectileConfig", fileName = "ProjectileConfig")]
    public class ProjectileConfig : EntityConfig
    {
        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/ExplosiveProjectile";
        [field: SerializeField, Min(0)] public float MoveSpeed { get; private set; } = 10;
        [field: SerializeField, Min(0)] public float DamageRadius { get; private set; } = 1.5f;
        [field: SerializeField, Min(0)] public float Lifetime { get; private set; } = 3;

        internal bool HasValidSettings()
        {
            return string.IsNullOrWhiteSpace(PrefabPath) == false
                && IsPositiveFinite(MoveSpeed)
                && IsPositiveFinite(DamageRadius)
                && IsPositiveFinite(Lifetime);
        }

        private static bool IsPositiveFinite(float value) => float.IsFinite(value) && value > 0;
    }
}
