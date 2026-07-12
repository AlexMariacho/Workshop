using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KvantWorkshop
{
    public class LevelManager
    {
        private readonly LevelData[] levels;
        private readonly BrickConfig[] brickConfigs;
        private readonly GameObject brickPrefab;
        private readonly Transform bricksContainer;
        private int currentLevelIndex = -1;

        public LevelData CurrentLevelData { get; private set; }
        public bool HasNextLevel => currentLevelIndex + 1 < levels.Length;
        public int RemainingBricks { get; private set; }

        public event Action<LevelData> OnLevelLoaded;
        public event Action OnAllBricksDestroyed;

        public LevelManager(LevelData[] levels, BrickConfig[] configs, GameObject brickPrefab, Transform container)
        {
            this.levels = levels;
            this.brickConfigs = configs;
            this.brickPrefab = brickPrefab;
            this.bricksContainer = container;
        }

        public void LoadLevel(int index)
        {
            if (index < 0 || index >= levels.Length) return;

            currentLevelIndex = index;
            CurrentLevelData = levels[index];

            var builder = ServiceLocator.Get<LevelBuilder>();
            if (builder != null)
            {
                builder.ClearBricks();
                builder.BuildLevel(CurrentLevelData);
            }
            else
            {
                ClearBricks();
                SpawnBricks();
            }

            RemainingBricks = CountDestructibleBricks(CurrentLevelData);
            OnLevelLoaded?.Invoke(CurrentLevelData);
        }

        public void LoadNextLevel()
        {
            if (HasNextLevel)
                LoadLevel(currentLevelIndex + 1);
        }

        public void OnBrickDestroyed()
        {
            RemainingBricks--;
            if (RemainingBricks <= 0)
                OnAllBricksDestroyed?.Invoke();
        }

        private void ClearBricks()
        {
            if (bricksContainer == null) return;

            for (int i = bricksContainer.childCount - 1; i >= 0; i--)
                Object.Destroy(bricksContainer.GetChild(i).gameObject);
        }

        private void SpawnBricks()
        {
            if (brickPrefab == null || bricksContainer == null || CurrentLevelData?.grid == null) return;

            var data = CurrentLevelData;
            for (int row = 0; row < data.rows; row++)
            {
                for (int col = 0; col < data.cols; col++)
                {
                    int idx = row * data.cols + col;
                    if (idx >= data.grid.Length) break;

                    var type = data.grid[idx];
                    if (type == BrickType.Empty) continue;

                    var config = GetConfig(type);
                    if (config == null) continue;

                    float x = col + 0.5f - data.cols * 0.5f;
                    float z = 4.5f - row * 0.5f;
                    var position = new Vector3(x, 0f, z);

                    var brickGo = Object.Instantiate(brickPrefab, position, Quaternion.identity, bricksContainer);
                    brickGo.name = $"Brick_{row}_{col}";

                    var brick = brickGo.GetComponent<Brick>();
                    if (brick == null)
                        brick = brickGo.AddComponent<Brick>();
                    brick.Initialize(config);
                }
            }
        }

        private BrickConfig GetConfig(BrickType type)
        {
            foreach (var config in brickConfigs)
            {
                if (config.brickType == type)
                    return config;
            }
            return null;
        }

        private static int CountDestructibleBricks(LevelData data)
        {
            if (data.grid == null) return 0;

            int count = 0;
            foreach (var type in data.grid)
            {
                if (type != BrickType.Empty && type != BrickType.Indestructible)
                    count++;
            }
            return count;
        }
    }
}
