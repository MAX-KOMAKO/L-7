using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.StatsFeature
{
    public class StatsEffectsList
    {
        public event Action<IStatsEffect> Added;
        public event Action<IStatsEffect> Removed;

        private readonly List<IStatsEffect> _elements = new();

        public IReadOnlyList<IStatsEffect> Elements => _elements;

        public void Add(IStatsEffect effect)
        {
            if (effect == null)
                throw new ArgumentNullException(nameof(effect));

            if (_elements.Contains(effect))
                throw new InvalidOperationException("The stat effect has already been added.");

            _elements.Add(effect);
            Added?.Invoke(effect);
        }

        public void Remove(IStatsEffect effect)
        {
            if (effect == null)
                throw new ArgumentNullException(nameof(effect));

            if (_elements.Remove(effect))
                Removed?.Invoke(effect);
        }
    }
}
