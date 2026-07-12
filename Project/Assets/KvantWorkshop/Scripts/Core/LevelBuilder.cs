using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KvantWorkshop
{
    public class LevelBuilder : MonoBehaviour
    {
        [SerializeField] private GameObject brickPrefab;
        [SerializeField] private Transform bricksContainer;
        [SerializeField] private BrickConfig[] brickConfigs;

        private readonly List<Brick> spawnedBricks = new List<Brick>();

        public IReadOnlyList<Brick> SpawnedBricks => spawnedBricks;

        public void BuildLevel(LevelData levelData)
        {
            ClearBricks();

            if (brickPrefab == null || bricksContainer == null || levelData?.grid == null) return;

            for (int row = 0; row < levelData.rows; row++)
            {
                for (int col = 0; col < levelData.cols; col++)
                {
                    int idx = row * levelData.cols + col;
                    if (idx >= levelData.grid.Length) break;

                    var type = levelData.grid[idx];
                    if (type == BrickType.Empty) continue;

                    var config = GetConfig(type);
                    if (config == null) continue;

                    float x = col + 0.5f - levelData.cols * 0.5f;
                    float z = 4.5f - row * 0.5f;
                    var position = new Vector3(x, 0f, z);

                    var brickGo = Object.Instantiate(brickPrefab, position, Quaternion.identity, bricksContainer);
                    brickGo.name = $"Brick_{row}_{col}";

                    var brick = brickGo.GetComponent<Brick>();
                    if (brick == null)
                        brick = brickGo.AddComponent<Brick>();
                    brick.Initialize(config);
                    spawnedBricks.Add(brick);
                }
            }
        }

        public void ClearBricks()
        {
            spawnedBricks.Clear();
            if (bricksContainer == null) return;

            for (int i = bricksContainer.childCount - 1; i >= 0; i--)
                Object.Destroy(bricksContainer.GetChild(i).gameObject);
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
    }
}
