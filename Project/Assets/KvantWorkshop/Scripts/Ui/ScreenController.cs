using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace KvantWorkshop
{
    public class ScreenController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameController _gameController;

        [Header("Panels")]
        [SerializeField] private UIPanel _startPanel;
        [SerializeField] private UIPanel _readyPanel;
        [SerializeField] private UIPanel _pausePanel;
        [SerializeField] private UIPanel _levelCompletePanel;
        [SerializeField] private UIPanel _gameOverPanel;
        [SerializeField] private UIPanel _victoryPanel;

        [Header("HUD")]
        [SerializeField] private UIPanel _hudPanel;

        [Header("Input Blocker")]
        [SerializeField] private GameObject _inputBlocker;

        [Header("Buttons")]
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _nextLevelButton;
        [SerializeField] private Button _tryAgainButton;
        [SerializeField] private Button _playAgainButton;
        [SerializeField] private Button _pauseButton;

        private UIPanel[] _modalPanels;

        private void OnEnable()
        {
            if (_gameController != null)
                _gameController.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            if (_gameController != null)
                _gameController.OnStateChanged -= HandleStateChanged;
        }

        private void Awake()
        {
            _modalPanels = new[] { _startPanel, _readyPanel, _pausePanel, _levelCompletePanel, _gameOverPanel, _victoryPanel };

            if (_playButton != null)
                _playButton.onClick.AddListener(HandlePlayClicked);

            if (_resumeButton != null)
                _resumeButton.onClick.AddListener(HandleResumeClicked);

            if (_restartButton != null)
                _restartButton.onClick.AddListener(HandleRestartClicked);

            if (_nextLevelButton != null)
                _nextLevelButton.onClick.AddListener(HandleNextLevelClicked);

            if (_tryAgainButton != null)
                _tryAgainButton.onClick.AddListener(HandleTryAgainClicked);

            if (_playAgainButton != null)
                _playAgainButton.onClick.AddListener(HandlePlayAgainClicked);

            if (_pauseButton != null)
                _pauseButton.onClick.AddListener(HandlePauseClicked);
        }

private void Start()
{
    ShowOnly(_startPanel);
    SetHudVisible(false);
}

private void HandleStateChanged(GameState state)
{
    switch (state)
    {
        case GameState.Start:
            ShowOnly(_startPanel);
            SetHudVisible(false);
            SetInputBlocker(true);
            break;

        case GameState.Ready:
            ShowOnly(_readyPanel);
            SetHudVisible(true);
            SetInputBlocker(false);
            break;

        case GameState.Playing:
            HideAllModals();
            SetHudVisible(true);
            SetInputBlocker(false);
            break;

        case GameState.Paused:
            ShowOnly(_pausePanel);
            SetHudVisible(true);
            SetInputBlocker(true);
            break;

        case GameState.LevelComplete:
            UpdatePanelScore(_levelCompletePanel);
            ShowOnly(_levelCompletePanel);
            SetHudVisible(true);
            SetInputBlocker(true);
            break;

        case GameState.GameOver:
            UpdatePanelScore(_gameOverPanel);
            ShowOnly(_gameOverPanel);
            SetHudVisible(true);
            SetInputBlocker(true);
            break;

        case GameState.Victory:
            UpdatePanelScore(_victoryPanel);
            ShowOnly(_victoryPanel);
            SetHudVisible(true);
            SetInputBlocker(true);
            break;
    }
}

        private void ShowOnly(UIPanel panel)
        {
            foreach (var p in _modalPanels)
            {
                if (p == panel)
                    p.Show();
                else
                    p.Hide();
            }
        }

        private void HideAllModals()
        {
            foreach (var p in _modalPanels)
                p.Hide();
        }

private void SetHudVisible(bool visible)
{
    if (_hudPanel == null)
        return;

    if (visible)
        _hudPanel.Show();
    else
        _hudPanel.Hide();
}

        private void SetInputBlocker(bool block)
        {
            if (_inputBlocker != null)
                _inputBlocker.SetActive(block);
        }

        private void HandlePlayClicked()
        {
            if (_gameController != null)
                _gameController.StartSession();
        }

        private void HandleResumeClicked()
        {
            if (_gameController != null)
                _gameController.ResumeGame();
        }

        private void HandleRestartClicked()
        {
            if (_gameController != null)
                _gameController.Restart();
        }

        private void HandleNextLevelClicked()
        {
            if (_gameController != null)
                _gameController.NextLevel();
        }

        private void HandleTryAgainClicked()
        {
            if (_gameController != null)
                _gameController.Restart();
        }

        private void HandlePlayAgainClicked()
        {
            if (_gameController != null)
                _gameController.Restart();
        }

        private void HandlePauseClicked()
        {
            if (_gameController != null)
                _gameController.PauseGame();
        }

private void UpdatePanelScore(UIPanel panel)
{
    if (panel == null || _gameController == null)
        return;

    var scoreText = panel.transform.Find("ScoreText");
    if (scoreText != null)
    {
        var text = scoreText.GetComponent<UnityEngine.UI.Text>();
        if (text != null)
            text.text = "SCORE: " + _gameController.Score;
    }
}

    }
}
