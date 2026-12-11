using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze
{
    public class KamikazeExplosionView : EntityView
    {
        [SerializeField] private ParticleSystem _explosionEffectPrefab;

        private Transform _sourceTransform;
        private IDisposable _subscription;

        protected override void OnEntityStartedWork(Entity entity)
        {
            if (_explosionEffectPrefab == null)
                throw new InvalidOperationException("Explosion effect prefab is not assigned.");

            _sourceTransform = entity.Transform;
            IReadOnlyVariable<bool> isDetonated = entity.IsDetonated;
            _subscription = isDetonated.Subscribe(OnDetonationChanged);
        }

        protected override void OnCleanup()
        {
            _subscription?.Dispose();
            _subscription = null;
            _sourceTransform = null;
        }

        private void OnDetonationChanged(bool oldValue, bool newValue)
        {
            if (oldValue == false && newValue)
            {
                ApplyVisual(() =>
                {
                    AudioManager.Instance?.PlayExplosion();
                    Instantiate(_explosionEffectPrefab, _sourceTransform.position, Quaternion.identity);
                });
            }
        }
    }
}
