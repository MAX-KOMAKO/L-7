using System;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public sealed class GameResult
    {
        public GameResult(GameOutcome outcome, int completedWaves, int awardedGold, int awardedDiamonds)
        {
            if (Enum.IsDefined(typeof(GameOutcome), outcome) == false)
                throw new ArgumentOutOfRangeException(nameof(outcome));

            if (completedWaves < 0 || awardedGold < 0 || awardedDiamonds < 0)
                throw new ArgumentOutOfRangeException(nameof(completedWaves));

            if (outcome != GameOutcome.Victory && (awardedGold != 0 || awardedDiamonds != 0))
                throw new ArgumentException("Only victory awards currency.");

            Outcome = outcome;
            CompletedWaves = completedWaves;
            AwardedGold = awardedGold;
            AwardedDiamonds = awardedDiamonds;
        }

        public GameOutcome Outcome { get; }
        public int CompletedWaves { get; }
        public int AwardedGold { get; }
        public int AwardedDiamonds { get; }
    }
}
