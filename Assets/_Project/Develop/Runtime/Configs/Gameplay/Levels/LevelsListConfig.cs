using Assets._Project.Develop.Runtime.Configs.Gameplay.Stages;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Levels
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Levels/NewLevelsListConfig", fileName = "LevelsListConfig")]
    public class LevelsListConfig : ScriptableObject
    {
        public const string CampaignCatalogPath = "Configs/Gameplay/Levels/L11CampaignLevelsListConfig";

        public const int CampaignLevelCount = 6;
        public const int CampaignWaveCount = 3;

        [SerializeField] private List<LevelConfig> _levels;

        public IReadOnlyList<LevelConfig> Levels => _levels;

        public static bool IsCampaignLevelNumber(int levelNumber)
            => levelNumber >= 1 && levelNumber <= CampaignLevelCount;

        public static int GetCampaignEnemyMultiplier(int levelNumber)
        {
            if (IsCampaignLevelNumber(levelNumber) == false)
                throw new ArgumentOutOfRangeException(nameof(levelNumber));

            return 1 << (levelNumber - 1);
        }

        public void ValidateForCampaign()
        {
            if (_levels == null || _levels.Count != CampaignLevelCount)
                throw new InvalidOperationException("The campaign must contain six levels.");

            for (int i = 0; i < _levels.Count; i++)
            {
                LevelConfig level = _levels[i];
                int levelNumber = i + 1;

                if (level == null || level.CampaignLevelNumber != levelNumber)
                    throw new InvalidOperationException($"Missing or incorrect campaign level {levelNumber}.");

                level.ValidateForWaves();

                if (level.StageConfigs.Count != CampaignWaveCount)
                    throw new InvalidOperationException($"Campaign level {levelNumber} must contain three waves.");

                if (i > 0)
                    ValidateEnemyScaling(_levels[0], level, GetCampaignEnemyMultiplier(levelNumber));
            }
        }

        public LevelConfig GetBy(int levelNumber)
        {
            int levelIndex = levelNumber - 1;

            return _levels[levelIndex];
        }

        private void ValidateEnemyScaling(LevelConfig baseLevel, LevelConfig level, int multiplier)
        {
            for (int i = 0; i < CampaignWaveCount; i++)
            {
                var baseWave = (WaveStageConfig)baseLevel.StageConfigs[i];
                var wave = (WaveStageConfig)level.StageConfigs[i];
                int expectedCount = checked(baseWave.TotalEnemyCount * multiplier);

                if (wave.TotalEnemyCount != expectedCount)
                    throw new InvalidOperationException($"Invalid enemy count in '{level.name}', wave {i + 1}.");

                for (int enemyIndex = 0; enemyIndex < expectedCount; enemyIndex++)
                {
                    if (wave.GetEnemyConfig(enemyIndex) != baseWave.GetEnemyConfig(enemyIndex / multiplier))
                        throw new InvalidOperationException($"Invalid enemy scaling in '{level.name}', wave {i + 1}.");
                }
            }
        }
    }
}
