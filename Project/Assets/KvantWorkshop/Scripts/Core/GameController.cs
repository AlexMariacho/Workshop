using System;
using UnityEngine;
using UnityEngine.Events;

namespace KvantWorkshop
{
    public enum GameState
    {
        Start,
        Ready,
        Playing,
        Paused,
        LevelComplete,
        GameOver,
        Victory
    }

    public class GameController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputController _inputController;
        [SerializeField] private PaddleController _paddleController;
        [SerializeField] private LevelController _levelController;
        [SerializeField] private BallController _ballPrefab;
        [SerializeField] private Transform _ballSpawn;

        [Header("Settings")]
        [SerializeField] private int _maxLives = 3;
        [SerializeField] private int _maxLevel = 3;

        public GameState State { get; private set; } = GameState.Start;
        public int Score { get; private set; }
        public int Lives { get; private set; }
        public int CurrentLevel { get; private set; } = 1;

        public event Action<GameState> OnStateChanged;
        public event Action<int> OnScoreChanged;
        public event Action<int> OnLivesChanged;
        public event Action<int> OnLevelChanged;

        private BallController _currentBall;
        private bool _ballLostReported;

        private void Awake()
        {
            ValidateReferences();
            _ballLostReported = false;
        }

        private void Start()
        {
            SetState(GameState.Start);
        }

        private void ValidateReferences()
        {
            if (_inputController == null)
                Debug.LogError($"[GameController] InputController is missing.", this);
            if (_paddleController == null)
                Debug.LogError($"[GameController] PaddleController is missing.", this);
            if (_levelController == null)
                Debug.LogError($"[GameController] LevelController is missing.", this);
            if (_ballPrefab == null)
                Debug.LogError($"[GameController] Ball Prefab is missing.", this);
            if (_ballSpawn == null)
                Debug.LogError($"[GameController] BallSpawn is missing.", this);
        }

        private void Update()
        {
            HandleInput();
        }

        private void HandleInput()
        {
            switch (State)
            {
                case GameState.Start:
                    if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                        StartSession();
                    break;

                case GameState.Ready:
                    if (IsLaunchInput())
                        LaunchBall();
                    break;

                case GameState.Playing:
                    if (Input.GetKeyDown(KeyCode.Escape))
                        PauseGame();
                    break;

                case GameState.Paused:
                    if (Input.GetKeyDown(KeyCode.Escape))
                        ResumeGame();
                    break;
            }
        }

        private bool IsLaunchInput()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                return true;

            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
                return !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(0);

            if (Input.GetMouseButtonDown(0))
                return !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();

            return false;
        }

        private void SetState(GameState newState)
        {
            var oldState = State;
            State = newState;
            Debug.Log($"[GameController] {oldState} -> {newState}");
            OnStateChanged?.Invoke(newState);
        }

        public void StartSession()
        {
            if (State != GameState.Start && State != GameState.GameOver && State != GameState.Victory)
                return;

            BeginNewSession();
        }

        private void BeginNewSession()
        {
            Score = 0;
            Lives = _maxLives;
            CurrentLevel = 1;

            OnScoreChanged?.Invoke(Score);
            OnLivesChanged?.Invoke(Lives);
            OnLevelChanged?.Invoke(CurrentLevel);

            _levelController.ClearBricks();
            _levelController.OnAllBricksDestroyed -= HandleLevelComplete;
            _levelController.OnAllBricksDestroyed -= HandleLevelComplete;

            PrepareLevel();
        }

        private void PrepareLevel()
        {
            _levelController.LoadLevel(CurrentLevel);
            _levelController.OnAllBricksDestroyed += HandleLevelComplete;
            SpawnBall();

            SetState(GameState.Ready);
        }

        public void Restart()
        {
            Time.timeScale = 1f;

            if (_currentBall != null)
            {
                _currentBall.OnDeathZoneHit -= HandleBallLost;
                DestroyImmediate(_currentBall.gameObject);
                _currentBall = null;
            }

            // Clean up orphan balls
            var orphans = FindObjectsOfType<BallController>();
            foreach (var orphan in orphans)
            {
                if (orphan != null)
                    DestroyImmediate(orphan.gameObject);
            }

            _ballLostReported = false;
            _levelController.ClearBricks();
            _levelController.OnAllBricksDestroyed -= HandleLevelComplete;
            _levelController.OnAllBricksDestroyed -= HandleLevelComplete;

            BeginNewSession();
        }

        private void SpawnBall()
        {
            if (_currentBall != null)
            {
                _currentBall.OnDeathZoneHit -= HandleBallLost;
                DestroyImmediate(_currentBall.gameObject);
                _currentBall = null;
            }

            // Clean up any orphan balls
            var orphans = FindObjectsOfType<BallController>();
            foreach (var orphan in orphans)
            {
                if (orphan != null && orphan != _currentBall)
                {
                    DestroyImmediate(orphan.gameObject);
                }
            }

            _currentBall = Instantiate(_ballPrefab, _ballSpawn.position, Quaternion.identity, _ballSpawn);
            _currentBall.AttachToPaddle(_paddleController.transform);
            _currentBall.OnDeathZoneHit += HandleBallLost;
            _ballLostReported = false;
        }

        private void LaunchBall()
        {
            if (_currentBall == null)
                return;

            _currentBall.Launch();
            SetState(GameState.Playing);
        }

private void HandleBallLost()
{
    if (_ballLostReported)
        return;

    _ballLostReported = true;

    if (_currentBall != null)
    {
        _currentBall.OnDeathZoneHit -= HandleBallLost;
        DestroyImmediate(_currentBall.gameObject);
        _currentBall = null;
    }

    Lives--;
    OnLivesChanged?.Invoke(Lives);

    if (Lives > 0)
    {
        SpawnBall();
        SetState(GameState.Ready);
    }
    else
    {
        _levelController.OnAllBricksDestroyed -= HandleLevelComplete;
        StartCoroutine(DelayedStateChange(GameState.GameOver, 0.3f));
    }
}

        public void AddScore(int points)
        {
            Score += points;
            OnScoreChanged?.Invoke(Score);
        }

        public void AddScoreFromBrick(int points)
        {
            AddScore(points);
        }

private void HandleLevelComplete()
{
    _levelController.OnAllBricksDestroyed -= HandleLevelComplete;
    KillCurrentBall();

    if (CurrentLevel >= _maxLevel)
    {
        StartCoroutine(DelayedStateChange(GameState.Victory, 0.3f));
    }
    else
    {
        StartCoroutine(DelayedStateChange(GameState.LevelComplete, 0.3f));
    }
}

        public void PauseGame()
        {
            if (State != GameState.Playing)
                return;

            Time.timeScale = 0f;
            SetState(GameState.Paused);
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused)
                return;

            Time.timeScale = 1f;
            SetState(GameState.Playing);
        }

            public void NextLevel()
    {
        if (State != GameState.LevelComplete)
            return;

        CurrentLevel++;
        OnLevelChanged?.Invoke(CurrentLevel);

        _ballLostReported = false;
        _levelController.ClearBricks();
        _levelController.OnAllBricksDestroyed -= HandleLevelComplete;
        _levelController.OnAllBricksDestroyed -= HandleLevelComplete;

        PrepareLevel();
    }

    private void KillCurrentBall()
    {
        if (_currentBall != null)
        {
            _currentBall.OnDeathZoneHit -= HandleBallLost;
            DestroyImmediate(_currentBall.gameObject);
            _currentBall = null;
        }
    }

    private System.Collections.IEnumerator DelayedStateChange(GameState newState, float delay)
    {
        yield return new WaitForSeconds(delay);
        SetState(newState);
    }

    
private void OnDestroy()
        {
            if (Time.timeScale == 0f)
                Time.timeScale = 1f;
        }
    }
}
