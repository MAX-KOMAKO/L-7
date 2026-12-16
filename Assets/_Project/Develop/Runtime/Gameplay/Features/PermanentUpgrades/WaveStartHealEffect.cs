using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.PermanentUpgrades
{
    public class WaveStartHealEffect
    {
        private const float PercentBase = 100f;

        private readonly float _percent;

        public WaveStartHealEffect(IReadOnlyPermanentUpgrades upgrades)
            => _percent = upgrades.GetPercent(PermanentUpgradeType.WaveHeal);

        public void Apply(Entity building)
        {
            if (_percent <= 0 || building == null || building.IsInit == false || building.IsDead.Value
                || building.CurrentHealth.Value <= 0)
                return;

            float maximum = building.MaxHealth.Value;
            building.CurrentHealth.Value = Mathf.Min(maximum, building.CurrentHealth.Value + maximum * (_percent / PercentBase));
        }
    }
}
