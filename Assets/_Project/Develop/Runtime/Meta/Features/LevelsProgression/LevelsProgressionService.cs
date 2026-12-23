using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Utilities.DataManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression
{
    public class LevelsProgressionService : IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        private const int FirstLevel = 1;

        private readonly List<int> _completedLevels = new();
        private readonly Dictionary<int, int> _campaignBestStars = new();

        public LevelsProgressionService(PlayerDataProvider playerDataProvider)
        {
            playerDataProvider.RegisterWriter(this);
            playerDataProvider.RegisterReader(this);
        }

        public bool IsLevelCompleted(int levelNumber) => _completedLevels.Contains(levelNumber);

        public void AddLevelToCompleted(int levelNumber)
        {
            if (IsLevelCompleted(levelNumber))
                return;

            _completedLevels.Add(levelNumber);
        }

        public bool CanPlay(int levelNumber)
        {
            return levelNumber == FirstLevel || IsPreviousLevelCompleted(levelNumber);
        }

        public int GetCampaignBestStars(int levelNumber)
        {
            ValidateCampaignLevelNumber(levelNumber);

            return _campaignBestStars.TryGetValue(levelNumber, out int stars) ? stars : 0;
        }

        public bool CanPlayCampaignLevel(int levelNumber)
        {
            if (LevelsListConfig.IsCampaignLevelNumber(levelNumber) == false)
                return false;

            return levelNumber == FirstLevel || GetCampaignBestStars(levelNumber - 1) > 0;
        }

        public void ValidateCampaignResult(int levelNumber, int stars)
        {
            ValidateCampaignLevelNumber(levelNumber);
            ValidateStars(stars);

            if (CanPlayCampaignLevel(levelNumber) == false)
                throw new InvalidOperationException("Cannot record a result for a locked campaign level.");
        }

        public void RecordCampaignResult(int levelNumber, int stars)
        {
            ValidateCampaignResult(levelNumber, stars);
            _campaignBestStars[levelNumber] = Math.Max(GetCampaignBestStars(levelNumber), stars);
        }

        internal void RestoreCampaignStars(PlayerData snapshot)
        {
            _campaignBestStars.Clear();

            foreach (KeyValuePair<int, int> result in snapshot.CampaignBestStars)
                _campaignBestStars.Add(result.Key, result.Value);
        }

        public void ReadFrom(PlayerData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (data.CampaignBestStars != null)
            {
                foreach (KeyValuePair<int, int> result in data.CampaignBestStars)
                {
                    ValidateCampaignLevelNumber(result.Key);
                    ValidateStars(result.Value);
                }
            }

            _completedLevels.Clear();

            if (data.CompletedLevels != null)
                _completedLevels.AddRange(data.CompletedLevels);

            _campaignBestStars.Clear();

            if (data.CampaignBestStars != null)
            {
                foreach (KeyValuePair<int, int> result in data.CampaignBestStars)
                    _campaignBestStars.Add(result.Key, result.Value);
            }
        }

        public void WriteTo(PlayerData data)
        {
            data.CompletedLevels = new List<int>(_completedLevels);
            data.CampaignBestStars = new Dictionary<int, int>(_campaignBestStars);
        }

        private bool IsPreviousLevelCompleted(int levelNumber) => IsLevelCompleted(levelNumber - 1);

        private void ValidateCampaignLevelNumber(int levelNumber)
        {
            if (LevelsListConfig.IsCampaignLevelNumber(levelNumber) == false)
                throw new ArgumentOutOfRangeException(nameof(levelNumber));
        }

        private void ValidateStars(int stars)
        {
            if (stars < 0 || stars > LevelsListConfig.CampaignWaveCount)
                throw new ArgumentOutOfRangeException(nameof(stars));
        }
    }
}
