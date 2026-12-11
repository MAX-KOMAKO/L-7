using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature
{
    public sealed class AreaDamageSoundView : AudioEntityView
    {
        private IDisposable _subscription;

        protected override void OnEntityStartedWork(Entity entity)
        {
            IReadOnlyEvent<Vector3> performed = entity.GetComponent<AreaDamagePerformed>().Value;
            _subscription = performed.Subscribe(OnAreaDamagePerformed);
        }

        protected override void OnCleanup()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnAreaDamagePerformed(Vector3 position) => ApplyVisual(() => AudioPlayer.PlayExplosion());
    }
}
