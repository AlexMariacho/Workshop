using UnityEngine;

namespace KvantWorkshop
{
    [CreateAssetMenu(fileName = "LevelData", menuName = "KvantWorkshop/LevelData")]
    public class LevelData : ScriptableObject
    {
        public string levelName = "Level 1";

        public float initialBallSpeed = 10f;

        public float ballAcceleration = 0.5f;

        public int cols = 11;

        public int rows = 8;

        public BrickType[] grid;
    }
}
