using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.PermanentUpgrades
{
    [CreateAssetMenu(menuName = "Configs/Meta/PermanentUpgrades", fileName = "PermanentUpgradesConfig")]
    public class PermanentUpgradesConfig : ScriptableObject
    {
        public const int MaxLevel = 3;
        public const int MaxCharges = 60;
        public const int LegacyCharges = 10;
        private const float MaxEffectPercent = 100f;

        [SerializeField] private int[] _prices = { 5, 10, 20 };
        [SerializeField, Min(1)] private int _healChargePrice = 2;
        [SerializeField, Min(1)] private int _firstEnemiesChargePrice = 3;
        [SerializeField, Min(1)] private int _clickDamageChargePrice = 4;
        [SerializeField] private float[] _healPercents = { 0, 10, 20, 30 };
        [SerializeField] private float[] _enemyDamagePercents = { 0, 25, 50, 75 };
        [SerializeField] private float[] _clickDamagePercents = { 0, 25, 50, 100 };
        [field: SerializeField, Min(1)] public int FirstEnemiesCount { get; private set; } = 3;

        public float GetPercent(PermanentUpgradeType type, int level)
        {
            if (level < 0 || level > MaxLevel)
                throw new ArgumentOutOfRangeException(nameof(level));

            return GetPercents(type)[level];
        }

        public int GetPrice(int level)
        {
            if (level < 0 || level >= MaxLevel)
                throw new ArgumentOutOfRangeException(nameof(level));

            return _prices[level];
        }

        public int GetChargePrice(PermanentUpgradeType type)
        {
            return type switch
            {
                PermanentUpgradeType.WaveHeal => _healChargePrice,
                PermanentUpgradeType.FirstEnemiesDamage => _firstEnemiesChargePrice,
                PermanentUpgradeType.ClickDamage => _clickDamageChargePrice,
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }

        public void Validate()
        {
            if (_prices == null || _prices.Length != MaxLevel || FirstEnemiesCount < 1
                || _healChargePrice <= 0 || _firstEnemiesChargePrice <= 0 || _clickDamageChargePrice <= 0)
                throw new InvalidOperationException("Invalid permanent upgrade config.");

            foreach (int price in _prices)
                if (price <= 0)
                    throw new InvalidOperationException("Upgrade price must be positive.");

            ValidatePercents(_healPercents, MaxEffectPercent);
            ValidatePercents(_enemyDamagePercents, MaxEffectPercent);
            ValidatePercents(_clickDamagePercents, float.MaxValue);
        }

        private float[] GetPercents(PermanentUpgradeType type)
        {
            switch (type)
            {
                case PermanentUpgradeType.WaveHeal:
                    return _healPercents;
                case PermanentUpgradeType.FirstEnemiesDamage:
                    return _enemyDamagePercents;
                case PermanentUpgradeType.ClickDamage:
                    return _clickDamagePercents;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        private void ValidatePercents(float[] values, float maximum)
        {
            if (values == null || values.Length != MaxLevel + 1 || values[0] != 0)
                throw new InvalidOperationException("Expected four upgrade values including zero.");

            for (int i = 1; i < values.Length; i++)
                if (float.IsFinite(values[i]) == false || values[i] < values[i - 1] || values[i] > maximum)
                    throw new InvalidOperationException("Invalid upgrade effect value.");
        }
    }
}
