using UnityEngine;
using UnityEngine.UI;

namespace KvantWorkshop
{
    public class HudController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameController _gameController;

        [Header("Text Elements")]
        [SerializeField] private Text _scoreText;
        [SerializeField] private Text _levelText;
        [SerializeField] private Image[] _lifeIndicators;

        [Header("Life Sprites")]
        [SerializeField] private Sprite _lifeOnSprite;
        [SerializeField] private Sprite _lifeOffSprite;

        private void OnEnable()
        {
            if (_gameController != null)
            {
                _gameController.OnScoreChanged += HandleScoreChanged;
                _gameController.OnLivesChanged += HandleLivesChanged;
                _gameController.OnLevelChanged += HandleLevelChanged;

                RefreshScore(_gameController.Score);
                RefreshLives(_gameController.Lives);
                RefreshLevel(_gameController.CurrentLevel);
            }
        }

        private void OnDisable()
        {
            if (_gameController != null)
            {
                _gameController.OnScoreChanged -= HandleScoreChanged;
                _gameController.OnLivesChanged -= HandleLivesChanged;
                _gameController.OnLevelChanged -= HandleLevelChanged;
            }
        }

        private void HandleScoreChanged(int value) => RefreshScore(value);
        private void HandleLivesChanged(int value) => RefreshLives(value);
        private void HandleLevelChanged(int value) => RefreshLevel(value);

        private void RefreshScore(int score)
        {
            if (_scoreText != null)
                _scoreText.text = $"SCORE\n{score}";
        }

        private void RefreshLevel(int level)
        {
            if (_levelText != null)
                _levelText.text = $"LEVEL {level}/3";
        }

private void RefreshLives(int lives)
{
    if (_lifeIndicators == null)
        return;

    for (int i = 0; i < _lifeIndicators.Length; i++)
    {
        if (_lifeIndicators[i] == null)
            continue;

        if (_lifeOnSprite != null && _lifeOffSprite != null)
        {
            _lifeIndicators[i].sprite = i < lives ? _lifeOnSprite : _lifeOffSprite;
        }
        else
        {
            var color = _lifeIndicators[i].color;
            color.a = i < lives ? 1f : 0.2f;
            _lifeIndicators[i].color = color;
        }
    }
}
    }
}
