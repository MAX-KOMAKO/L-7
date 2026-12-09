using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Mines
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Mines/NewMineConfig", fileName = "MineConfig")]
    public class MineConfig : ScriptableObject
    {
        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/Mine";
        [field: SerializeField, Min(1)] public int Cost { get; private set; }
        [field: SerializeField, Min(0)] public float TriggerRadius { get; private set; }
        [field: SerializeField, Min(0)] public float DamageRadius { get; private set; }
        [field: SerializeField, Min(0)] public float Damage { get; private set; }
    }
}
