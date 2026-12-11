using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze
{
    public sealed class KamikazeExplosionSoundView : AudioEntityView
    {
        private IDisposable _subscription;

        protected override void OnEntityStartedWork(Entity entity)
        {
            IReadOnlyVariable<bool> isDetonated = entity.IsDetonated;
            _subscription = isDetonated.Subscribe(OnDetonationChanged);
        }

        protected override void OnCleanup()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnDetonationChanged(bool oldValue, bool newValue)
        {
            if (oldValue == false && newValue)
                ApplyVisual(() => AudioPlayer.PlayExplosion());
        }
    }
}
