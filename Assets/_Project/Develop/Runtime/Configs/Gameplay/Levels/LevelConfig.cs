using Assets._Project.Develop.Runtime.Configs.Gameplay.Stages;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Levels
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Levels/NewLevelConfig", fileName = "LevelConfig")]
    public class LevelConfig : ScriptableObject
    {
        private const int DefaultSpawnBatchSize = 1;

        [SerializeField] private List<StageConfig> _stageConfigs;
        [SerializeField, Min(DefaultSpawnBatchSize)] private int _spawnBatchSize = DefaultSpawnBatchSize;

        [field: SerializeField, Min(0)] public int CampaignLevelNumber { get; private set; }

        [field: SerializeField, Min(0)] public float BuildingMaxHealth { get; private set; }

        [field: SerializeField, Min(0)] public int RewardGold { get; private set; }
        [field: SerializeField, Min(0)] public int RewardDiamond { get; private set; }
        [field: SerializeField, Min(0)] public float RestDuration { get; private set; }
        [field: SerializeField] public Vector2 FieldHalfExtents { get; private set; }
        [field: SerializeField, Min(0)] public float BuildingExclusionRadius { get; private set; }

        public IReadOnlyList<StageConfig> StageConfigs => _stageConfigs;

        public int SpawnBatchSize => _spawnBatchSize == 0 ? DefaultSpawnBatchSize : _spawnBatchSize;

        public void ValidateForWaves()
        {
            if (_stageConfigs == null || _stageConfigs.Count == 0 || float.IsFinite(BuildingMaxHealth) == false
                || BuildingMaxHealth <= 0 || RewardGold < 0 || RewardDiamond < 0 || SpawnBatchSize < DefaultSpawnBatchSize
                || float.IsFinite(RestDuration) == false || RestDuration <= 0
                || float.IsFinite(FieldHalfExtents.x) == false || FieldHalfExtents.x <= 0
                || float.IsFinite(FieldHalfExtents.y) == false || FieldHalfExtents.y <= 0
                || float.IsFinite(BuildingExclusionRadius) == false || BuildingExclusionRadius <= 0
                || BuildingExclusionRadius > Mathf.Min(FieldHalfExtents.x, FieldHalfExtents.y))
            {
                throw new InvalidOperationException($"Level '{name}' has invalid wave settings.");
            }

            foreach (StageConfig stage in _stageConfigs)
            {
                if (stage is not WaveStageConfig wave)
                {
                    throw new InvalidOperationException($"Level '{name}' must contain only wave stages.");
                }

                wave.Validate(FieldHalfExtents);
            }
        }
    }
}
