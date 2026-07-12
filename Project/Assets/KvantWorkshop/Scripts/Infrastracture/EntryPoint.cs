using UnityEngine;

namespace KvantWorkshop
{
    public class EntryPoint : MonoBehaviour
    {
        [SerializeField] private GameSettings gameSettings;
        [SerializeField] private LevelData[] levelDataAssets;
        [SerializeField] private BrickConfig[] brickConfigs;
        [SerializeField] private GameObject brickPrefab;
        [SerializeField] private Transform bricksContainer;
        [SerializeField] private GameObject powerUpPrefab;
        [SerializeField] private Transform activePowerUps;

        private GameManager gameManager;

        private void Awake()
        {
            var inputService = new InputService();
            ServiceLocator.Register<IInputService>(inputService);

            ServiceLocator.Register(new ScoreManager(gameSettings));
            ServiceLocator.Register(new LevelManager(levelDataAssets, brickConfigs, brickPrefab, bricksContainer));
            ServiceLocator.Register(new PowerUpManager(powerUpPrefab, activePowerUps));

            gameManager = new GameManager(gameSettings);
            gameManager.Initialize();
            ServiceLocator.Register(gameManager);
        }

        private void Start()
        {
            gameManager?.StartGame();
        }

        private void Update()
        {
            gameManager?.Update();
        }
    }
}
