using System;

namespace KvantWorkshop
{
    public class ScoreManager
    {
        private readonly GameSettings settings;

        public int Score { get; private set; }
        public int Lives { get; private set; }

        public event Action<int> OnScoreChanged;
        public event Action<int> OnLivesChanged;

        public ScoreManager(GameSettings settings)
        {
            this.settings = settings;
            Reset();
        }

        public void AddScore(int points)
        {
            Score += points;
            OnScoreChanged?.Invoke(Score);
        }

        public void LoseLife()
        {
            Lives--;
            OnLivesChanged?.Invoke(Lives);
        }

        public void AddLife()
        {
            if (Lives < settings.maxLives)
            {
                Lives++;
                OnLivesChanged?.Invoke(Lives);
            }
        }

        public void Reset()
        {
            Score = 0;
            Lives = settings.startLives;
            OnScoreChanged?.Invoke(Score);
            OnLivesChanged?.Invoke(Lives);
        }
    }
}
