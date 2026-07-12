using UnityEngine;

namespace KvantWorkshop
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "KvantWorkshop/GameSettings")]
    public class GameSettings : ScriptableObject
    {
        [Header("Lives")]
        public int maxLives = 5;
        public int startLives = 3;

        [Header("Field")]
        public int fieldWidth = 12;
        public int fieldHeight = 10;

        [Header("Paddle")]
        public float paddleSpeed = 8f;
    }
}
