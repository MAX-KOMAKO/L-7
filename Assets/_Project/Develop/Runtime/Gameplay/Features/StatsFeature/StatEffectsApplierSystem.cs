using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.StatsFeature
{
    public class StatEffectsApplierSystem : IInitializableSystem, IDisposableSystem
    {
        private StatsEffectsList _statsEffects;
        private Dictionary<StatTypes, float> _baseStats;
        private ReactiveVariable<Dictionary<StatTypes, float>> _modifiedStats;

        public void OnInit(Entity entity)
        {
            _statsEffects = entity.StatsEffects;
            _baseStats = entity.BaseStats;
            _modifiedStats = entity.ModifiedStats;

            if (_statsEffects == null || _baseStats == null || _modifiedStats == null)
                throw new InvalidOperationException("Stat component values must be assigned.");

            RecalculateStats();
            _statsEffects.Added += OnStatEffectChanged;
            _statsEffects.Removed += OnStatEffectChanged;
        }

        public void OnDispose()
        {
            _statsEffects.Added -= OnStatEffectChanged;
            _statsEffects.Removed -= OnStatEffectChanged;
        }

        private void OnStatEffectChanged(IStatsEffect effect) => RecalculateStats();

        private void RecalculateStats()
        {
            Dictionary<StatTypes, float> stats = new(_baseStats);

            foreach (IStatsEffect effect in _statsEffects.Elements)
                effect.ApplyTo(stats);

            foreach (KeyValuePair<StatTypes, float> stat in stats)
            {
                if (float.IsFinite(stat.Value) == false || stat.Value < 0)
                    throw new InvalidOperationException($"Invalid modified stat: {stat.Key}.");
            }

            _modifiedStats.Value = stats;
        }
    }
}
