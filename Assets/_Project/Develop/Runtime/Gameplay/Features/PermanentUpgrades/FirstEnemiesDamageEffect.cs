using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.PermanentUpgrades
{
    public class FirstEnemiesDamageEffect
    {
        private const float PercentBase = 100f;

        private readonly float _percent;
        private readonly int _count;

        public FirstEnemiesDamageEffect(IReadOnlyPermanentUpgrades upgrades)
        {
            _percent = upgrades.GetPercent(PermanentUpgradeType.FirstEnemiesDamage);
            _count = upgrades.FirstEnemiesCount;
        }

        public void Apply(Entity enemy, int spawned)
        {
            if (_percent <= 0 || spawned > _count || enemy.IsInit == false || enemy.IsDead.Value)
                return;

            enemy.TakeDamageRequest.Invoke(enemy.MaxHealth.Value * (_percent / PercentBase));
        }
    }
}
