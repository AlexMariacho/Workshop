using UnityEngine;
using TMPro;

namespace KvantWorkshop
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI livesText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI countdownText;
        [SerializeField] private GameObject pauseButton;

        private ScoreManager scoreManager;
        private LevelManager levelManager;
        private GameManager gameManager;

        private void Start()
        {
            scoreManager = ServiceLocator.Get<ScoreManager>();
            levelManager = ServiceLocator.Get<LevelManager>();
            gameManager = ServiceLocator.Get<GameManager>();
        }

        private void OnEnable()
        {
            if (scoreManager != null)
            {
                scoreManager.OnScoreChanged += OnScoreChanged;
                scoreManager.OnLivesChanged += OnLivesChanged;
            }
            if (levelManager != null)
                levelManager.OnLevelLoaded += OnLevelLoaded;
            if (gameManager != null)
            {
                gameManager.OnStateChanged += OnStateChanged;
                gameManager.OnCountdown += OnCountdown;
                gameManager.OnCountdownComplete += OnCountdownComplete;
            }
        }

        private void OnDisable()
        {
            if (scoreManager != null)
            {
                scoreManager.OnScoreChanged -= OnScoreChanged;
                scoreManager.OnLivesChanged -= OnLivesChanged;
            }
            if (levelManager != null)
                levelManager.OnLevelLoaded -= OnLevelLoaded;
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= OnStateChanged;
                gameManager.OnCountdown -= OnCountdown;
                gameManager.OnCountdownComplete -= OnCountdownComplete;
            }
        }

        private void OnScoreChanged(int score)
        {
            scoreText.text = $"SCORE: {score:D4}";
        }

        private void OnLivesChanged(int lives)
        {
            livesText.text = new string('\u2661', lives);
        }

        private void OnLevelLoaded(LevelData data)
        {
            levelText.text = data.levelName;
        }

        private void OnCountdown(float time)
        {
            countdownText.gameObject.SetActive(true);
            countdownText.text = Mathf.CeilToInt(time).ToString();
        }

        private void OnCountdownComplete()
        {
            countdownText.text = "GO!";
        }

        private void OnStateChanged(GameState oldState, GameState newState)
        {
            bool showPause = newState == GameState.AimMode || newState == GameState.Playing;
            pauseButton.SetActive(showPause);

            if (newState != GameState.AimMode && countdownText != null)
                countdownText.gameObject.SetActive(false);
        }

        public void OnPauseClicked()
        {
            gameManager?.Pause();
        }
    }
}
