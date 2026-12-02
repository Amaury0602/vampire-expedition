using System.Collections.Generic;
using Pooling;
using UnityEngine;

namespace SpinHero
{
    public class Map : MonoBehaviour
    {
        [SerializeField] private MapSettings _settings;

        private readonly Dictionary<Vector2Int, MapElement> _elements = new Dictionary<Vector2Int, MapElement>();

        public MapSettings Settings
        {
            get { return _settings; }
        }

        public int Seed { get; private set; }

        public Vector2Int CenterCell
        {
            get { return new Vector2Int(_settings.Width / 2, _settings.Height / 2); }
        }

        public Vector2 CenterWorld
        {
            get { return CellToWorld(CenterCell); }
        }

        public IReadOnlyDictionary<Vector2Int, MapElement> Elements
        {
            get { return _elements; }
        }

        public void Init()
        {
            if (_settings == null || _settings.BlockPrefab == null)
            {
                Debug.LogError("[Map] Init : missing MapSettings or BlockPrefab.", this);
                return;
            }

            Pooler.SetPool(_settings.BlockPrefab, EstimateBlockCount());
            Generate();
        }

        public void Generate()
        {
            Clear();

            Seed = _settings.Seed != 0 ? _settings.Seed : Random.Range(1, int.MaxValue);
            Debug.Log($"[Map] Generate : seed {Seed}");

            System.Random random = new System.Random(Seed);
            Vector2Int center = CenterCell;

            for (int x = 0; x < _settings.Width; x++)
            {
                for (int y = 0; y < _settings.Height; y++)
                {
                    Vector2Int cell = new Vector2Int(x, y);

                    if (IsBorder(cell))
                    {
                        Place(_settings.WallBlock, cell);
                        continue;
                    }

                    if (Vector2Int.Distance(cell, center) <= _settings.EmptyRadius)
                    {
                        continue;
                    }

                    if (random.NextDouble() >= _settings.FillChance)
                    {
                        continue;
                    }

                    BlockSettings block = PickBlock(random);
                    if (block != null)
                    {
                        Place(block, cell);
                    }
                }
            }
        }

        public Block Place(BlockSettings settings, Vector2Int cell)
        {
            if (settings == null || _elements.ContainsKey(cell))
            {
                return null;
            }

            Block block = _settings.BlockPrefab.Get(CellToWorld(cell), Quaternion.identity);
            block.transform.SetParent(transform, true);
            block.Setup(settings);
            Add(block, cell);
            return block;
        }

        public void Add(MapElement element, Vector2Int cell)
        {
            element.SetCoordinates(cell);
            _elements[cell] = element;
        }

        public void Remove(MapElement element)
        {
            if (_elements.TryGetValue(element.Coordinates, out MapElement current) && current == element)
            {
                _elements.Remove(element.Coordinates);
            }
        }

        public bool TryGet(Vector2Int cell, out MapElement element)
        {
            return _elements.TryGetValue(cell, out element);
        }

        public void Clear()
        {
            List<MapElement> elements = new List<MapElement>(_elements.Values);
            _elements.Clear();

            for (int i = 0; i < elements.Count; i++)
            {
                if (elements[i] != null)
                {
                    elements[i].Release();
                }
            }
        }

        public Vector2 CellToWorld(Vector2Int cell)
        {
            Vector2 origin = transform.position;
            return origin + new Vector2((cell.x + 0.5f) * _settings.CellSize, (cell.y + 0.5f) * _settings.CellSize);
        }

        public Vector2Int WorldToCell(Vector2 position)
        {
            Vector2 local = position - (Vector2)transform.position;
            return new Vector2Int(Mathf.FloorToInt(local.x / _settings.CellSize), Mathf.FloorToInt(local.y / _settings.CellSize));
        }

        public bool IsInside(Vector2Int cell)
        {
            return cell.x >= 0 && cell.y >= 0 && cell.x < _settings.Width && cell.y < _settings.Height;
        }

        private bool IsBorder(Vector2Int cell)
        {
            return cell.x == 0 || cell.y == 0 || cell.x == _settings.Width - 1 || cell.y == _settings.Height - 1;
        }

        private BlockSettings PickBlock(System.Random random)
        {
            float total = 0f;
            for (int i = 0; i < _settings.Blocks.Count; i++)
            {
                BlockWeight entry = _settings.Blocks[i];
                if (entry != null && entry.Block != null && entry.Weight > 0f)
                {
                    total += entry.Weight;
                }
            }

            if (total <= 0f)
            {
                return null;
            }

            float roll = (float)random.NextDouble() * total;
            for (int i = 0; i < _settings.Blocks.Count; i++)
            {
                BlockWeight entry = _settings.Blocks[i];
                if (entry == null || entry.Block == null || entry.Weight <= 0f)
                {
                    continue;
                }

                roll -= entry.Weight;
                if (roll <= 0f)
                {
                    return entry.Block;
                }
            }

            return _settings.Blocks[_settings.Blocks.Count - 1].Block;
        }

        private int EstimateBlockCount()
        {
            int border = 2 * (_settings.Width + _settings.Height);
            int inner = Mathf.CeilToInt(_settings.Width * _settings.Height * _settings.FillChance);
            return Mathf.Max(1, border + inner);
        }
    }
}
