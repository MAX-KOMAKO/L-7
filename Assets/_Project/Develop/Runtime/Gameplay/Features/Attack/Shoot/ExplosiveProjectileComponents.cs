using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Shoot
{
    public class ProjectileLifetimeRemaining : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}
