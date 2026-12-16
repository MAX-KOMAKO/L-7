using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Stages
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Stages/NewWaveStageConfig", fileName = "WaveStageConfig")]
    public class WaveStageConfig : StageConfig
    {
        [field: SerializeField] public EntityConfig EnemyConfig { get; private set; }
        [field: SerializeField, Min(1)] public int EnemyCount { get; private set; }
        [SerializeField] private List<EnemyGroupConfig> _enemyGroups = new();
        [field: SerializeField, Min(0)] public float SpawnDistance { get; private set; }
        [field: SerializeField, Min(0)] public float SpawnInterval { get; private set; }

        public int TotalEnemyCount
        {
            get
            {
                if (_enemyGroups == null || _enemyGroups.Count == 0)
                    return EnemyCount;

                int total = 0;
                foreach (EnemyGroupConfig group in _enemyGroups)
                    total = checked(total + group.Count);

                return total;
            }
        }

        public EntityConfig GetEnemyConfig(int index)
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (_enemyGroups == null || _enemyGroups.Count == 0)
            {
                if (index < EnemyCount)
                    return EnemyConfig;
            }
            else
            {
                foreach (EnemyGroupConfig group in _enemyGroups)
                {
                    if (index < group.Count)
                        return group.EnemyConfig;

                    index -= group.Count;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }

        internal void Validate(Vector2 fieldHalfExtents)
        {
            if (IsPositiveFinite(SpawnInterval) == false || IsPositiveFinite(SpawnDistance) == false
                || SpawnDistance > Mathf.Min(fieldHalfExtents.x, fieldHalfExtents.y))
                throw new InvalidOperationException($"Wave '{name}' has an invalid spawn distance or interval.");

            if (_enemyGroups == null || _enemyGroups.Count == 0)
            {
                ValidateGroup(EnemyConfig, EnemyCount);
                return;
            }

            long total = 0;
            foreach (EnemyGroupConfig group in _enemyGroups)
            {
                if (group == null)
                    throw new InvalidOperationException($"Wave '{name}' contains an empty enemy group.");

                ValidateGroup(group.EnemyConfig, group.Count);
                total += group.Count;
            }

            if (total > int.MaxValue)
                throw new InvalidOperationException($"Wave '{name}' has too many enemies.");
        }

        private void ValidateGroup(EntityConfig enemyConfig, int count)
        {
            float minimumSpawnDistance;
            switch (enemyConfig)
            {
                case KamikazeConfig kamikaze when kamikaze.HasValidSettings():
                    minimumSpawnDistance = kamikaze.SelfExplosionDistance;
                    break;
                case ShooterConfig shooter when shooter.HasValidSettings():
                    minimumSpawnDistance = shooter.AttackDistance;
                    break;
                default:
                    throw new InvalidOperationException($"Wave '{name}' requires a valid enemy config.");
            }

            if (count <= 0 || SpawnDistance <= minimumSpawnDistance)
                throw new InvalidOperationException($"Wave '{name}' has an invalid count or spawn distance.");
        }

        private static bool IsPositiveFinite(float value) => float.IsFinite(value) && value > 0;
    }
}
