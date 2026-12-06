using System.Collections.Generic;
using Pooling;
using UnityEngine;

namespace TunnelDigger
{
    public class Tunnel : MonoBehaviour
    {
        [SerializeField] private TunnelSettings _settings;

        private readonly Dictionary<Vector2Int, TunnelElement> _elements = new Dictionary<Vector2Int, TunnelElement>();
        private readonly HashSet<Block> _fallen = new HashSet<Block>();

        public TunnelSettings Settings
        {
            get { return _settings; }
        }

        public int Seed { get; private set; }

        public float StartX
        {
            get { return transform.position.x; }
        }

        public void Init()
        {
            if (_settings == null || _settings.BlockPrefab == null)
            {
                Debug.LogError("[Tunnel] Init : missing TunnelSettings or BlockPrefab.", this);
                return;
            }

            Pooler.SetPool(_settings.BlockPrefab, _settings.Length * _settings.Height);
        }

        public void Generate()
        {
            Clear();

            Seed = _settings.Seed != 0 ? _settings.Seed : Random.Range(1, int.MaxValue);
            Debug.Log($"[Tunnel] Generate : seed {Seed}");

            System.Random random = new System.Random(Seed);
            int lastColumn = _settings.Length - 1;
            int topRow = _settings.Height - 1;
            int emptyCells = 0;

            for (int x = 0; x < _settings.Length; x++)
            {
                for (int y = 0; y < _settings.Height; y++)
                {
                    Vector2Int cell = new Vector2Int(x, y);

                    bool isEndWall = _settings.BedrockEndWall && x == lastColumn;
                    bool isCeiling = _settings.BedrockCeiling && y == topRow;

                    if ((isEndWall || isCeiling) && _settings.Bedrock != null)
                    {
                        Place(_settings.Bedrock, cell);
                        continue;
                    }

                    BlockSettings block = PickBlock(x, random);
                    if (block != null)
                    {
                        Place(block, cell);
                    }
                    else
                    {
                        emptyCells++;
                    }
                }
            }

            if (emptyCells > 0)
            {
                Debug.LogWarning($"[Tunnel] Generate : {emptyCells} cells left empty. Check TunnelSettings.Layers (a layer with StartColumn 0, assigned blocks, weights > 0).", _settings);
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
            block.Setup(settings, _settings.CellSize);
            block.SetCoordinates(cell);
            _elements[cell] = block;
            return block;
        }

        public void Remove(TunnelElement element)
        {
            if (_elements.TryGetValue(element.Coordinates, out TunnelElement current) && current == element)
            {
                _elements.Remove(element.Coordinates);
            }
        }

        public void AddFallen(Block block)
        {
            _fallen.Add(block);
        }

        public bool TryGet(Vector2Int cell, out TunnelElement element)
        {
            return _elements.TryGetValue(cell, out element);
        }

        public void Clear()
        {
            List<TunnelElement> elements = new List<TunnelElement>(_elements.Values);
            elements.AddRange(_fallen);
            _elements.Clear();
            _fallen.Clear();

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

        public float GetDistance(float x)
        {
            return Mathf.Max(0f, (x - StartX) / _settings.CellSize);
        }

        private BlockSettings PickBlock(int column, System.Random random)
        {
            TunnelLayer layer = GetLayer(column);
            if (layer == null)
            {
                return null;
            }

            float total = 0f;
            for (int i = 0; i < layer.Blocks.Count; i++)
            {
                BlockWeight entry = layer.Blocks[i];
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
            BlockSettings last = null;

            for (int i = 0; i < layer.Blocks.Count; i++)
            {
                BlockWeight entry = layer.Blocks[i];
                if (entry == null || entry.Block == null || entry.Weight <= 0f)
                {
                    continue;
                }

                last = entry.Block;
                roll -= entry.Weight;
                if (roll <= 0f)
                {
                    return entry.Block;
                }
            }

            return last;
        }

        private TunnelLayer GetLayer(int column)
        {
            TunnelLayer best = null;

            for (int i = 0; i < _settings.Layers.Count; i++)
            {
                TunnelLayer layer = _settings.Layers[i];
                if (layer == null || layer.StartColumn > column)
                {
                    continue;
                }

                if (best == null || layer.StartColumn > best.StartColumn)
                {
                    best = layer;
                }
            }

            return best;
        }
    }
}
