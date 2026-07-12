using System;
using System.Collections.Generic;
using UnityEngine;

namespace KvantWorkshop
{
    public class LevelController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _bricksContainer;
        [SerializeField] private Brick _brickPrefab;
        [SerializeField] private GameController _gameController;

        [Header("Level Assets")]
        [SerializeField] private LevelData _level01;
        [SerializeField] private LevelData _level02;
        [SerializeField] private LevelData _level03;

        [Header("Row Colors")]
        [SerializeField] private Color[] _rowColors = new Color[]
        {
            new Color(0.0f, 0.85f, 1.0f),
            new Color(0.6f, 0.3f, 1.0f),
            new Color(1.0f, 0.4f, 0.5f),
            new Color(1.0f, 0.85f, 0.1f),
            new Color(0.0f, 0.75f, 0.85f),
            new Color(0.7f, 0.4f, 0.9f)
        };

        public event Action OnAllBricksDestroyed;

        private List<Brick> _activeBricks = new List<Brick>();
        private int _remainingBricks;

        private void Awake()
        {
            ValidateReferences();
        }

        private void ValidateReferences()
        {
            if (_brickPrefab == null)
                Debug.LogError($"[LevelController] Brick Prefab is missing.", this);
            if (_gameController == null)
                Debug.LogError($"[LevelController] GameController is missing.", this);
        }

        public void LoadLevel(int levelIndex)
        {
            LevelData data = GetLevelData(levelIndex);
            if (data == null)
            {
                Debug.LogError($"[LevelController] Level {levelIndex} data not found.", this);
                return;
            }

            _remainingBricks = 0;

            var stepX = data.BrickWidth + data.GapX;
            var startX = -((data.GridWidth - 1) * stepX) * 0.5f;

            for (int row = 0; row < data.GridHeight; row++)
            {
                var rowColor = _rowColors[row % _rowColors.Length];
                var y = data.StartY - row * (data.BrickHeight + data.GapY);

                for (int col = 0; col < data.GridWidth; col++)
                {
                    var cellType = data.GetCell(col, row);
                    if (cellType == CellType.Empty)
                        continue;

                    var x = startX + col * stepX;
                    var position = new Vector3(x, y, 0f);

                    var brick = Instantiate(_brickPrefab, position, Quaternion.identity, _bricksContainer);
                    var brickComponent = brick;

                    var brickType = cellType == CellType.Tough ? BrickType.Tough : BrickType.Normal;
                    brickComponent.SetType(brickType, rowColor);
                    brickComponent.OnDestroyed += HandleBrickDestroyed;

                    _activeBricks.Add(brickComponent);
                    _remainingBricks++;
                }
            }

            if (_remainingBricks == 0)
            {
                NotifyComplete();
            }
        }

        private LevelData GetLevelData(int index)
        {
            return index switch
            {
                1 => _level01,
                2 => _level02,
                3 => _level03,
                _ => null
            };
        }

        private void HandleBrickDestroyed(Brick brick)
        {
            if (brick == null)
                return;

            brick.OnDestroyed -= HandleBrickDestroyed;
            _activeBricks.Remove(brick);

            if (_gameController != null)
                _gameController.AddScoreFromBrick(brick.ScoreValue);

            _remainingBricks--;
            if (_remainingBricks <= 0)
            {
                NotifyComplete();
            }
        }

        private void NotifyComplete()
        {
            OnAllBricksDestroyed?.Invoke();
        }

        public void ClearBricks()
        {
            OnAllBricksDestroyed = null;

            foreach (var brick in _activeBricks)
            {
                if (brick != null)
                {
                    brick.OnDestroyed -= HandleBrickDestroyed;
                    DestroyImmediate(brick.gameObject);
                }
            }

            _activeBricks.Clear();
            _remainingBricks = 0;
        }
    }
}
