using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Building
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Building/NewPlayerExplosionConfig", fileName = "PlayerExplosionConfig")]
    public class PlayerExplosionConfig : ScriptableObject
    {
        [field: SerializeField, Min(0)] public float Damage { get; private set; }
        [field: SerializeField, Min(0)] public float Radius { get; private set; }
    }
}
