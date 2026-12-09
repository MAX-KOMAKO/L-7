using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze
{
    public class SelfExplosionDistance : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class SelfExplosionDamage : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class SelfExplosionRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }
}
