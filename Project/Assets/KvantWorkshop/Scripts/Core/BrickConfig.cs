using UnityEngine;

namespace KvantWorkshop
{
    [CreateAssetMenu(fileName = "BrickConfig", menuName = "KvantWorkshop/BrickConfig")]
    public class BrickConfig : ScriptableObject
    {
        public BrickType brickType;

        [Min(1)]
        public int hp = 1;

        public int points = 10;

        public Color color = Color.white;

        public Material material;

        [Range(0f, 1f)]
        public float powerUpDropChance = 0.2f;
    }
}
