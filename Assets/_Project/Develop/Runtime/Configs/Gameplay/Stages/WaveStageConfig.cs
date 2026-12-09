using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Stages
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Stages/NewWaveStageConfig", fileName = "WaveStageConfig")]
    public class WaveStageConfig : StageConfig
    {
        [field: SerializeField] public EntityConfig EnemyConfig { get; private set; }
        [field: SerializeField, Min(1)] public int EnemyCount { get; private set; }
        [field: SerializeField, Min(0)] public float SpawnDistance { get; private set; }
        [field: SerializeField, Min(0)] public float SpawnInterval { get; private set; }

        internal void Validate(Vector2 fieldHalfExtents)
        {
            if (EnemyConfig is not KamikazeConfig kamikaze || kamikaze.HasValidSettings() == false)
            {
                throw new InvalidOperationException($"Wave '{name}' requires a valid kamikaze config.");
            }

            if (EnemyCount <= 0 || IsPositiveFinite(SpawnInterval) == false)
            {
                throw new InvalidOperationException($"Wave '{name}' has an invalid count or interval.");
            }

            if (IsPositiveFinite(SpawnDistance) == false || SpawnDistance <= kamikaze.SelfExplosionDistance
                || SpawnDistance > Mathf.Min(fieldHalfExtents.x, fieldHalfExtents.y))
            {
                throw new InvalidOperationException($"Wave '{name}' has an invalid spawn distance.");
            }
        }

        private static bool IsPositiveFinite(float value) => float.IsFinite(value) && value > 0;
    }
}
