using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Entities/NewKamikazeConfig", fileName = "KamikazeConfig")]
    public class KamikazeConfig : EntityConfig
    {
        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/Kamikaze";
        [field: SerializeField, Min(0)] public float MaxHealth { get; private set; }
        [field: SerializeField, Min(0)] public float MoveSpeed { get; private set; }
        [field: SerializeField, Min(0)] public float RotationSpeed { get; private set; }
        [field: SerializeField, Min(0)] public float SelfExplosionDistance { get; private set; }
        [field: SerializeField, Min(0)] public float SelfExplosionDamage { get; private set; }
        [field: SerializeField, Min(0)] public float DeathProcessTime { get; private set; } = 0.6f;

        internal bool HasValidSettings()
        {
            return string.IsNullOrWhiteSpace(PrefabPath) == false
                && IsPositiveFinite(MaxHealth)
                && IsPositiveFinite(MoveSpeed)
                && IsPositiveFinite(RotationSpeed)
                && IsPositiveFinite(SelfExplosionDistance)
                && float.IsFinite(SelfExplosionDamage) && SelfExplosionDamage >= 0
                && float.IsFinite(DeathProcessTime) && DeathProcessTime >= 0;
        }

        private static bool IsPositiveFinite(float value) => float.IsFinite(value) && value > 0;
    }
}
