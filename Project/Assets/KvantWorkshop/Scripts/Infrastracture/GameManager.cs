using System;
using System.Collections.Generic;
using UnityEngine;

namespace KvantWorkshop
{
    public class GameManager
    {
        private static readonly Dictionary<GameState, HashSet<GameState>> ValidTransitions = new()
        {
            { GameState.MainMenu, new() { GameState.AimMode } },
            { GameState.AimMode, new() { GameState.Playing } },
            { GameState.Playing, new() { GameState.AimMode, GameState.Paused, GameState.LevelComplete, GameState.Victory, GameState.GameOver } },
            { GameState.Paused, new() { GameState.Playing, GameState.AimMode, GameState.MainMenu } },
            { GameState.LevelComplete, new() { GameState.AimMode } },
            { GameState.GameOver, new() { GameState.AimMode, GameState.MainMenu } },
            { GameState.Victory, new() { GameState.MainMenu } },
        };

        public GameState CurrentState { get; private set; } = GameState.MainMenu;

        private GameState previousState;
        private readonly GameSettings settings;

        private float countdownTimer;
        private bool isCountingDown;

        private bool isPendingGameOver;
        private float gameOverDelayTimer;

        public event Action<GameState, GameState> OnStateChanged;
        public event Action<float> OnCountdown;
        public event Action OnCountdownComplete;

        public GameManager(GameSettings settings)
        {
            this.settings = settings;
        }

        public void Initialize()
        {
            var levelManager = ServiceLocator.Get<LevelManager>();
            if (levelManager != null)
            {
                levelManager.OnAllBricksDestroyed += OnAllBricksDestroyed;
                levelManager.OnLevelLoaded += OnLevelLoaded;
            }
        }

        public void Update()
        {
            var input = ServiceLocator.Get<IInputService>();
            if (input == null) return;

            if (isCountingDown)
            {
                countdownTimer -= Time.deltaTime;
                OnCountdown?.Invoke(countdownTimer);
                if (countdownTimer <= 0f)
                {
                    isCountingDown = false;
                    OnCountdownComplete?.Invoke();
                }
            }

            if (isPendingGameOver)
            {
                gameOverDelayTimer -= Time.deltaTime;
                if (gameOverDelayTimer <= 0f)
                {
                    isPendingGameOver = false;
                    SetState(GameState.GameOver);
                }
            }

            if (input.IsLaunchPressed() && CurrentState == GameState.AimMode && !isCountingDown)
                LaunchBall();

            if (input.IsPausePressed())
            {
                if (CurrentState == GameState.Playing)
                    Pause();
                else if (CurrentState == GameState.Paused)
                    Resume();
            }

            if (input.IsQuickRestartPressed() && CanQuickRestart())
                Restart();
        }

        public void StartGame()
        {
            var scoreManager = ServiceLocator.Get<ScoreManager>();
            scoreManager?.Reset();

            var levelManager = ServiceLocator.Get<LevelManager>();
            levelManager?.LoadLevel(0);

            SetState(GameState.AimMode);
        }

        public void LaunchBall()
        {
            if (CurrentState == GameState.AimMode && !isCountingDown)
                SetState(GameState.Playing);
        }

        public void Pause()
        {
            if (CurrentState == GameState.Playing)
            {
                previousState = CurrentState;
                Time.timeScale = 0f;
                SetState(GameState.Paused);
            }
        }

        public void Resume()
        {
            if (CurrentState == GameState.Paused)
            {
                Time.timeScale = 1f;
                SetState(previousState);
            }
        }

        public void OnBallLost()
        {
            var scoreManager = ServiceLocator.Get<ScoreManager>();
            scoreManager?.LoseLife();

            if (scoreManager != null && scoreManager.Lives > 0)
            {
                SetState(GameState.AimMode);
            }
            else
            {
                isPendingGameOver = true;
                gameOverDelayTimer = 0.5f;
            }
        }

        public void OnAllBricksDestroyed()
        {
            var levelManager = ServiceLocator.Get<LevelManager>();
            if (levelManager != null && levelManager.HasNextLevel)
                SetState(GameState.LevelComplete);
            else
                SetState(GameState.Victory);
        }

        public void NextLevel()
        {
            if (CurrentState == GameState.LevelComplete)
            {
                var levelManager = ServiceLocator.Get<LevelManager>();
                levelManager?.LoadNextLevel();
                SetState(GameState.AimMode);
            }
        }

        public void Restart()
        {
            if (CurrentState == GameState.Paused)
                Time.timeScale = 1f;

            var scoreManager = ServiceLocator.Get<ScoreManager>();
            scoreManager?.Reset();

            var levelManager = ServiceLocator.Get<LevelManager>();
            levelManager?.LoadLevel(0);

            SetState(GameState.AimMode);
        }

        public void ReturnToMenu()
        {
            if (CurrentState == GameState.Paused)
                Time.timeScale = 1f;

            SetState(GameState.MainMenu);
        }

        public void Quit()
        {
            Application.Quit();
        }

        private void OnLevelLoaded(LevelData data)
        {
            SetState(GameState.AimMode);
        }

        private void SetState(GameState newState)
        {
            if (CurrentState == newState) return;

            if (!IsTransitionValid(CurrentState, newState))
            {
                Debug.LogWarning($"[GameManager] Invalid transition: {CurrentState} -> {newState}");
                return;
            }

            var oldState = CurrentState;
            CurrentState = newState;

            if (newState == GameState.AimMode)
                StartCountdown();

            OnStateChanged?.Invoke(oldState, newState);
            Debug.Log($"[GameManager] State: {oldState} -> {newState}");
        }

        private void StartCountdown()
        {
            isCountingDown = true;
            countdownTimer = 1.5f;
        }

        private bool CanQuickRestart()
        {
            return CurrentState == GameState.Playing
                || CurrentState == GameState.Paused
                || CurrentState == GameState.LevelComplete;
        }

        private static bool IsTransitionValid(GameState from, GameState to)
        {
            return ValidTransitions.TryGetValue(from, out var allowed) && allowed.Contains(to);
        }
    }
}
