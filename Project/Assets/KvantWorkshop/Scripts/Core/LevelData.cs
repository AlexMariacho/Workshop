using UnityEngine;

namespace KvantWorkshop
{
    public enum CellType
    {
        Empty = 0,
        Normal = 1,
        Tough = 2
    }

    [CreateAssetMenu(fileName = "LevelData", menuName = "KvantWorkshop/Level Data")]
    public class LevelData : ScriptableObject
    {
        [SerializeField] private int _gridWidth = 9;
        [SerializeField] private int _gridHeight = 4;
        [SerializeField] private float _brickWidth = 0.9f;
        [SerializeField] private float _brickHeight = 0.42f;
        [SerializeField] private float _gapX = 0.1f;
        [SerializeField] private float _gapY = 0.1f;
        [SerializeField] private float _startY = 3.27f;
        [SerializeField] private CellType[] _cells;

        public int GridWidth => _gridWidth;
        public int GridHeight => _gridHeight;
        public float BrickWidth => _brickWidth;
        public float BrickHeight => _brickHeight;
        public float GapX => _gapX;
        public float GapY => _gapY;
        public float StartY => _startY;

        public CellType GetCell(int x, int y)
        {
            if (_cells == null || x < 0 || x >= _gridWidth || y < 0 || y >= _gridHeight)
                return CellType.Empty;

            var index = y * _gridWidth + x;
            if (index < 0 || index >= _cells.Length)
                return CellType.Empty;

            return _cells[index];
        }

        private void OnValidate()
        {
            var required = _gridWidth * _gridHeight;
            if (_cells == null || _cells.Length != required)
            {
                var old = _cells;
                _cells = new CellType[required];
                if (old != null)
                {
                    System.Array.Copy(old, _cells, Mathf.Min(old.Length, required));
                }
            }
        }
    }
}
