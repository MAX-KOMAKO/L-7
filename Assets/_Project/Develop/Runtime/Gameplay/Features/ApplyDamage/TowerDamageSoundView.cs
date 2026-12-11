using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage
{
    public sealed class TowerDamageSoundView : AudioEntityView
    {
        private IDisposable _subscription;

        protected override void OnEntityStartedWork(Entity entity)
        {
            if (entity.HasComponent<IsBuilding>() == false)
                throw new InvalidOperationException("TowerDamageSoundView requires a building entity.");

            IReadOnlyEvent<float> damageEvent = entity.TakeDamageEvent;
            _subscription = damageEvent.Subscribe(OnDamaged);
        }

        protected override void OnCleanup()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnDamaged(float damage)
        {
            if (damage > 0)
                ApplyVisual(() => AudioPlayer.PlayTowerHit());
        }
    }
}
