using UnityEngine;

namespace KvantWorkshop
{
    public class ScreenVisibilityController : MonoBehaviour
    {
        [SerializeField] private PauseMenuUI pauseMenu;
        [SerializeField] private GameOverUI gameOver;
        [SerializeField] private LevelCompleteUI levelComplete;
        [SerializeField] private VictoryUI victory;

        private GameManager gameManager;
        private ScoreManager scoreManager;

        private void Start()
        {
            gameManager = ServiceLocator.Get<GameManager>();
            scoreManager = ServiceLocator.Get<ScoreManager>();

            if (gameManager != null)
                gameManager.OnStateChanged += OnStateChanged;

            HideAll();
        }

        private void OnDestroy()
        {
            if (gameManager != null)
                gameManager.OnStateChanged -= OnStateChanged;
        }

        private void OnStateChanged(GameState oldState, GameState newState)
        {
            HideAll();

            switch (newState)
            {
                case GameState.Paused:
                    pauseMenu?.SetVisible(true);
                    break;
                case GameState.GameOver:
                    gameOver?.SetVisible(true, scoreManager?.Score ?? 0);
                    break;
                case GameState.LevelComplete:
                    levelComplete?.SetVisible(true, scoreManager?.Score ?? 0);
                    break;
                case GameState.Victory:
                    victory?.SetVisible(true, scoreManager?.Score ?? 0);
                    break;
            }
        }

        private void HideAll()
        {
            pauseMenu?.SetVisible(false);
            gameOver?.SetVisible(false, 0);
            levelComplete?.SetVisible(false, 0);
            victory?.SetVisible(false, 0);
        }
    }
}
