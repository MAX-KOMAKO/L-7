using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Placement
{
    public interface IPlacementStrategy
    {
        PlacementType Type { get; }
        int Cost { get; }
        Entity Create(Vector3 position);
        void Deactivate(Entity entity);
    }
}
