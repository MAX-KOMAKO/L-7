using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Puddles
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Puddles/NewPuddleConfig", fileName = "PuddleConfig")]
    public class PuddleConfig : ScriptableObject
    {
        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/Puddle";
        [field: SerializeField, Min(1)] public int Cost { get; private set; } = 35;
        [field: SerializeField, Min(0)] public float DamageRadius { get; private set; } = 2;
        [field: SerializeField, Min(0)] public float Damage { get; private set; } = 5;
        [field: SerializeField, Min(0)] public float DamageInterval { get; private set; } = 0.5f;

        internal bool HasValidSettings()
        {
            return string.IsNullOrWhiteSpace(PrefabPath) == false
                && float.IsFinite(DamageRadius) && DamageRadius > 0
                && float.IsFinite(Damage) && Damage >= 0
                && float.IsFinite(DamageInterval) && DamageInterval > 0;
        }
    }
}
