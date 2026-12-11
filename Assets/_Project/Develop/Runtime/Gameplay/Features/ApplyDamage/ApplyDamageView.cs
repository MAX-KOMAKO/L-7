using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage
{
    [RequireComponent(typeof(Animator))]
    public class ApplyDamageView : EntityView
    {
        private const float DamageWavesLifetime = 0.8f;

        private static readonly int DamageKey = Animator.StringToHash("TakeDamage");

        [SerializeField] private Animator _animator;
        [SerializeField] private GameObject _damageWavesPrefab;

        private Transform _sourceTransform;

        private IDisposable _subscription;

        private void OnValidate()
        {
            if (_animator == null)
            {
                _animator = GetComponent<Animator>();
            }
        }

        protected override void OnEntityStartedWork(Entity entity)
        {
            if (_animator == null)
            {
                _animator = GetComponent<Animator>();
            }

            _sourceTransform = entity.Transform;

            IReadOnlyEvent<float> damageEvent = entity.TakeDamageEvent;
            _subscription = damageEvent.Subscribe(OnDamaged);
        }

        protected override void OnCleanup()
        {
            _subscription?.Dispose();
            _subscription = null;
            _sourceTransform = null;
        }

        private void OnDamaged(float damage)
        {
            ApplyVisual(() =>
            {
                _animator.SetTrigger(DamageKey);

                if (damage > 0)
                {
                    AudioManager.Instance?.PlayTowerHit();
                }

                if (damage > 0 && _damageWavesPrefab != null)
                {
                    GameObject waves = Instantiate(_damageWavesPrefab, _sourceTransform.position, Quaternion.identity);
                    Destroy(waves, DamageWavesLifetime);
                }
            });
        }
    }
}
