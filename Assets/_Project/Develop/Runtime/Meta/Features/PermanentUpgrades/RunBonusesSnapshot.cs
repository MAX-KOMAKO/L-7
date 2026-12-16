using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades
{
    public sealed class RunBonusesSnapshot : IReadOnlyPermanentUpgrades
    {
        private readonly Dictionary<PermanentUpgradeType, int> _charges = new();
        private readonly Dictionary<PermanentUpgradeType, float> _percents = new();
        private readonly Dictionary<PermanentUpgradeType, bool> _active = new();

        internal RunBonusesSnapshot(PermanentUpgradesService upgrades)
        {
            FirstEnemiesCount = upgrades.FirstEnemiesCount;

            foreach (PermanentUpgradeType type in Enum.GetValues(typeof(PermanentUpgradeType)))
            {
                int charges = upgrades.GetCharges(type);
                bool active = upgrades.GetLevel(type) > 0 && charges > 0;
                _charges.Add(type, charges);
                _active.Add(type, active);
                _percents.Add(type, active ? upgrades.GetPercent(type) : 0);
            }
        }

        public int FirstEnemiesCount { get; }

        public int GetCharges(PermanentUpgradeType type) => _charges[type];

        public bool IsActive(PermanentUpgradeType type) => _active[type];

        public float GetPercent(PermanentUpgradeType type) => _percents[type];
    }
}
