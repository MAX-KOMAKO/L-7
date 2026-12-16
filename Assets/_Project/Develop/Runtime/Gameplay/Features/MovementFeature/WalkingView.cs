using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature
{
    [RequireComponent(typeof(Animator))]
    public class WalkingView : EntityView
    {
        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

        [SerializeField] private Animator _animator;

        private IDisposable _subscription;

        private void OnValidate()
        {
            if (_animator == null)
                _animator = GetComponent<Animator>();
        }

        protected override void OnEntityStartedWork(Entity entity)
        {
            if (_animator == null)
                _animator = GetComponent<Animator>();

            IReadOnlyVariable<bool> value = entity.IsMoving;
            _subscription = value.Subscribe(OnValueChanged);
            _animator.SetBool(IsWalkingHash, value.Value);
        }

        protected override void OnCleanup()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnValueChanged(bool oldValue, bool newValue)
            => ApplyVisual(() => _animator.SetBool(IsWalkingHash, newValue));
    }
}
