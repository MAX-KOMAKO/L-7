using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.StatsFeature
{
    public class AreaDamageStatSynchronizerSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveVariable<float> _damage;
        private IDisposable _statsSubscription;

        public void OnInit(Entity entity)
        {
            _damage = entity.AreaDamage;
            ReactiveVariable<Dictionary<StatTypes, float>> modifiedStats = entity.ModifiedStats;

            if (_damage == null || modifiedStats == null)
                throw new InvalidOperationException("Area damage requires initialized stats.");

            SynchronizeDamage(modifiedStats.Value);
            _statsSubscription = modifiedStats.Subscribe(OnStatsChanged);
        }

        public void OnDispose()
        {
            _statsSubscription?.Dispose();
            _statsSubscription = null;
        }

        private void OnStatsChanged(Dictionary<StatTypes, float> oldStats, Dictionary<StatTypes, float> stats)
            => SynchronizeDamage(stats);

        private void SynchronizeDamage(Dictionary<StatTypes, float> stats)
        {
            if (stats == null || stats.TryGetValue(StatTypes.Damage, out float damage) == false
                || float.IsFinite(damage) == false || damage < 0)
                throw new InvalidOperationException("Modified damage must be finite and non-negative.");

            _damage.Value = damage;
        }
    }
}
