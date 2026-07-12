using System;
using UnityEngine;

namespace KvantWorkshop
{
    public class GameManager
    {
        public GameState State { get; private set; } = GameState.MainMenu;

        private GameState previousState;
        private readonly GameSettings settings;
        private readonly IInputService input;

        public event Action<GameState, GameState> OnStateChanged;

        public GameManager(GameSettings settings, IInputService input)
        {
            this.settings = settings;
            this.input = input;
        }

        public void Update()
        {
            if (input.IsLaunchPressed() && State == GameState.AimMode)
                LaunchBall();

            if (input.IsPausePressed())
            {
                if (State == GameState.Playing || State == GameState.AimMode)
                    Pause();
                else if (State == GameState.Paused)
                    Resume();
            }

            if (input.IsQuickRestartPressed())
                Restart();
        }

        public void StartGame()
        {
            SetState(GameState.AimMode);
        }

        public void LaunchBall()
        {
            if (State == GameState.AimMode)
                SetState(GameState.Playing);
        }

        public void Pause()
        {
            if (State == GameState.Playing || State == GameState.AimMode)
            {
                previousState = State;
                SetState(GameState.Paused);
            }
        }

        public void Resume()
        {
            if (State == GameState.Paused)
                SetState(previousState);
        }

        public void OnBallLost()
        {
            var scoreManager = ServiceLocator.Get<ScoreManager>();
            scoreManager?.LoseLife();

            if (scoreManager != null && scoreManager.Lives > 0)
                SetState(GameState.AimMode);
            else
                SetState(GameState.GameOver);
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
            var levelManager = ServiceLocator.Get<LevelManager>();
            levelManager?.LoadNextLevel();
            SetState(GameState.AimMode);
        }

        public void Restart()
        {
            var scoreManager = ServiceLocator.Get<ScoreManager>();
            scoreManager?.Reset();

            var levelManager = ServiceLocator.Get<LevelManager>();
            levelManager?.LoadLevel(0);

            SetState(GameState.AimMode);
        }

        public void ReturnToMenu()
        {
            SetState(GameState.MainMenu);
        }

        public void Quit()
        {
            Application.Quit();
        }

        private void SetState(GameState newState)
        {
            if (State == newState) return;

            var oldState = State;
            State = newState;
            OnStateChanged?.Invoke(oldState, newState);

            Debug.Log($"[GameManager] State: {oldState} -> {newState}");
        }
    }
}
