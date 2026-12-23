using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Placement
{
    public interface IPlacementAbility
    {
        PlacementType Type { get; }
        int Cost { get; }
        Entity Create(Vector3 position);
    }
}
