using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature
{
    public class AreaDamageView : EntityView
    {
        [SerializeField] private ParticleSystem _explosionEffectPrefab;

        private IDisposable _subscription;

        protected override void OnEntityStartedWork(Entity entity)
        {
            if (_explosionEffectPrefab == null)
                throw new InvalidOperationException("Explosion effect prefab is not assigned.");

            IReadOnlyEvent<Vector3> performed = entity.GetComponent<AreaDamagePerformed>().Value;
            _subscription = performed.Subscribe(OnAreaDamagePerformed);
        }

        protected override void OnCleanup()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnAreaDamagePerformed(Vector3 position)
        {
            ApplyVisual(() =>
            {
                AudioManager.Instance?.PlayExplosion();
                Instantiate(_explosionEffectPrefab, position, Quaternion.identity);
            });
        }
    }
}
