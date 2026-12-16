using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Puddles
{
    public class IsPuddleActive : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class PuddleDamageInterval : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}
