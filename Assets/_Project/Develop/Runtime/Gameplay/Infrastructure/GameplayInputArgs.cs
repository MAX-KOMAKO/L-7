using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayInputArgs : IInputSceneArgs
    {
        public GameplayInputArgs(int levelNumber)
        {
            LevelNumber = levelNumber;
        }

        public GameplayInputArgs(LevelConfig level)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            level.ValidateForWaves();
            Level = level;
            LevelNumber = level.CampaignLevelNumber;
        }

        public int LevelNumber { get; }
        public LevelConfig Level { get; }
    }
}
