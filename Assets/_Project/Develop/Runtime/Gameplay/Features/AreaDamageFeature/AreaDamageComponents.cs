using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature
{
    public class AreaDamage : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class AreaDamageRadius : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class AreaDamageMask : IEntityComponent
    {
        public LayerMask Value;
    }

    public class AreaDamageRequest : IEntityComponent
    {
        public ReactiveEvent<Vector3> Value;
    }

    public class AreaDamagePerformed : IEntityComponent
    {
        public ReactiveEvent<Vector3> Value;
    }
}
