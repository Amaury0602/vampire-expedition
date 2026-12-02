using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace SpinHero
{
    public class Fog : MonoBehaviour
    {
        [SerializeField] private Tilemap _tilemap;
        [SerializeField] private TileBase _fogTile;

        [field: SerializeField] public float RevealRadius { get; private set; } = 3f;

        private bool[,] _revealed = new bool[0, 0];
        private Vector2Int _lastCell = new Vector2Int(int.MinValue, int.MinValue);
        private bool _isInitialized;

        public event Action<Vector2Int> CellRevealed;

        public void Init()
        {
            Map map = SpinGame.Level.Map;
            MapSettings settings = map.Settings;

            if (_tilemap == null || _fogTile == null)
            {
                Debug.LogError("[Fog] Init : missing Tilemap or fog tile.", this);
                return;
            }

            AlignGrid(map);

            _revealed = new bool[settings.Width, settings.Height];
            _lastCell = new Vector2Int(int.MinValue, int.MinValue);
            FillFog(settings.Width, settings.Height);
            _isInitialized = true;

            RevealAround(SpinGame.Level.Spinner.Position);
        }

        public bool IsRevealed(Vector2Int cell)
        {
            if (!IsInside(cell))
            {
                return false;
            }

            return _revealed[cell.x, cell.y];
        }

        public void RevealAround(Vector2 position)
        {
            if (!_isInitialized)
            {
                return;
            }

            Vector2Int center = SpinGame.Level.Map.WorldToCell(position);
            if (center == _lastCell)
            {
                return;
            }

            _lastCell = center;

            int range = Mathf.CeilToInt(RevealRadius);
            float sqrRadius = RevealRadius * RevealRadius;

            for (int dx = -range; dx <= range; dx++)
            {
                for (int dy = -range; dy <= range; dy++)
                {
                    if (dx * dx + dy * dy > sqrRadius)
                    {
                        continue;
                    }

                    Reveal(new Vector2Int(center.x + dx, center.y + dy));
                }
            }
        }

        public void Reveal(Vector2Int cell)
        {
            if (!IsInside(cell) || _revealed[cell.x, cell.y])
            {
                return;
            }

            _revealed[cell.x, cell.y] = true;
            _tilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), null);
            CellRevealed?.Invoke(cell);
        }

        private void FixedUpdate()
        {
            if (!_isInitialized || SpinGame.Level == null)
            {
                return;
            }

            Spinner spinner = SpinGame.Level.Spinner;
            if (spinner == null || !spinner.IsMoving)
            {
                return;
            }

            RevealAround(spinner.Position);
        }

        private void AlignGrid(Map map)
        {
            GridLayout layout = _tilemap.layoutGrid;
            if (layout is Grid grid)
            {
                float size = map.Settings.CellSize;
                grid.cellSize = new Vector3(size, size, 0f);
                grid.transform.position = map.transform.position;
            }

            _tilemap.transform.localPosition = Vector3.zero;
        }

        private void FillFog(int width, int height)
        {
            _tilemap.ClearAllTiles();

            TileBase[] tiles = new TileBase[width * height];
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i] = _fogTile;
            }

            _tilemap.SetTilesBlock(new BoundsInt(0, 0, 0, width, height, 1), tiles);
        }

        private bool IsInside(Vector2Int cell)
        {
            return cell.x >= 0 && cell.y >= 0 && cell.x < _revealed.GetLength(0) && cell.y < _revealed.GetLength(1);
        }
    }
}
