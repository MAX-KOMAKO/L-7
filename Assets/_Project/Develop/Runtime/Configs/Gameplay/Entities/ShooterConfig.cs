using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Entities/NewShooterConfig", fileName = "ShooterConfig")]
    public class ShooterConfig : EntityConfig
    {
        private const float MaxAimTolerance = 180;

        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/Shooter";
        [field: SerializeField, Min(0)] public float MaxHealth { get; private set; } = 20;
        [field: SerializeField, Min(0)] public float MoveSpeed { get; private set; } = 1.5f;
        [field: SerializeField, Min(0)] public float RotationSpeed { get; private set; } = 360;
        [field: SerializeField, Min(0)] public float AttackDistance { get; private set; } = 4;
        [field: SerializeField, Min(0)] public float InstantAttackDamage { get; private set; } = 5;
        [field: SerializeField, Min(0)] public float AttackProcessTime { get; private set; } = 0.3f;
        [field: SerializeField, Min(0)] public float AttackDelayTime { get; private set; } = 0.2f;
        [field: SerializeField, Min(0)] public float AttackCooldown { get; private set; } = 1.7f;
        [field: SerializeField, Range(0, MaxAimTolerance)] public float AimTolerance { get; private set; } = 3;
        [field: SerializeField, Min(0)] public float DeathProcessTime { get; private set; } = 0.6f;

        internal bool HasValidSettings()
        {
            return string.IsNullOrWhiteSpace(PrefabPath) == false
                && IsPositiveFinite(MaxHealth)
                && IsPositiveFinite(MoveSpeed)
                && IsPositiveFinite(RotationSpeed)
                && IsPositiveFinite(AttackDistance)
                && IsPositiveFinite(AttackProcessTime)
                && IsPositiveFinite(AttackDelayTime)
                && AttackDelayTime <= AttackProcessTime
                && IsNonNegativeFinite(AttackCooldown)
                && IsNonNegativeFinite(InstantAttackDamage)
                && IsNonNegativeFinite(DeathProcessTime)
                && IsNonNegativeFinite(AimTolerance) && AimTolerance <= MaxAimTolerance;
        }

        private static bool IsPositiveFinite(float value) => float.IsFinite(value) && value > 0;

        private static bool IsNonNegativeFinite(float value) => float.IsFinite(value) && value >= 0;
    }
}
