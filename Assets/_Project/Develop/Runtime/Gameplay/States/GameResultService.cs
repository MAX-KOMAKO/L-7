using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.DataManagment;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameResultService
    {
        private readonly PlayerStatsService _stats;
        private readonly WalletService _wallet;
        private readonly PermanentUpgradesService _upgrades;
        private readonly RunBonusesSnapshot _bonuses;
        private readonly LevelsProgressionService _progression;
        private readonly StageProviderService _stages;
        private readonly int _campaignLevelNumber;
        private readonly ReactiveVariable<GameResult> _result = new();

        private bool _isCommitting;

        public GameResultService(PlayerStatsService stats, WalletService wallet,
            PermanentUpgradesService upgrades, RunBonusesSnapshot bonuses,
            LevelsProgressionService progression, StageProviderService stages, int campaignLevelNumber)
        {
            _stats = stats ?? throw new ArgumentNullException(nameof(stats));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _upgrades = upgrades ?? throw new ArgumentNullException(nameof(upgrades));
            _bonuses = bonuses ?? throw new ArgumentNullException(nameof(bonuses));
            _progression = progression ?? throw new ArgumentNullException(nameof(progression));
            _stages = stages ?? throw new ArgumentNullException(nameof(stages));
            _campaignLevelNumber = campaignLevelNumber;
        }

        public IReadOnlyVariable<GameResult> Result => _result;
        public bool IsOpen => _result.Value == null && _isCommitting == false;

        public bool TryCommit(GameResult result, Action validateOutcome, Action applyOutcome)
        {
            if (IsOpen == false)
                return false;

            if (result == null || result.Outcome == GameOutcome.Error)
                throw new ArgumentException("Expected a completed run result.", nameof(result));

            if (validateOutcome == null)
                throw new ArgumentNullException(nameof(validateOutcome));

            if (applyOutcome == null)
                throw new ArgumentNullException(nameof(applyOutcome));

            _isCommitting = true;

            try
            {
                Validate(result);
                validateOutcome();

                PlayerData snapshot = CaptureProfile();

                try
                {
                    applyOutcome();
                    _upgrades.ConsumeRunCharges(_bonuses);

                    if (_campaignLevelNumber != 0)
                        _progression.RecordCampaignResult(_campaignLevelNumber, result.CompletedWaves);
                }
                catch
                {
                    RestoreProfile(snapshot);

                    throw;
                }

                _result.SetValueSafely(result, Debug.LogException);

                return true;
            }
            finally
            {
                _isCommitting = false;
            }
        }

        public void Abort()
        {
            if (IsOpen)
                _result.SetValueSafely(new GameResult(GameOutcome.Error, 0, 0, 0), Debug.LogException);
        }

        private void Validate(GameResult result)
        {
            if (result.CompletedWaves != _stages.CompletedStagesCount)
                throw new InvalidOperationException("Result must match completed waves.");

            _upgrades.ValidateRunConsumption(_bonuses);

            if (_campaignLevelNumber != 0)
                _progression.ValidateCampaignResult(_campaignLevelNumber, result.CompletedWaves);
        }

        private PlayerData CaptureProfile()
        {
            PlayerData snapshot = new() { WalletData = new() };

            _wallet.WriteTo(snapshot);
            _stats.WriteTo(snapshot);
            _progression.WriteTo(snapshot);
            _upgrades.WriteTo(snapshot);

            return snapshot;
        }

        private void RestoreProfile(PlayerData snapshot)
        {
            _upgrades.RestoreRunCharges(snapshot);
            _progression.RestoreCampaignStars(snapshot);
            _stats.RestoreRunStats(snapshot);
            _wallet.RestoreRunBalances(snapshot);
        }
    }
}
