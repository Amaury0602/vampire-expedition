using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class FogOfWar : MonoBehaviour
    {
        [Title("Fog")]
        [SerializeField] private Color32 _fogColor = new Color32(0, 0, 0, 255);
        [SerializeField] private float _revealRadius = 1f;

        private SpriteRenderer _renderer;
        private Texture2D _texture;
        private Color32[] _pixels;
        private bool[] _revealed;
        private int _width;
        private int _height;
        private float _cellSize;
        private Vector2 _origin;
        private bool _dirty;

        public void Init(Tunnel tunnel)
        {
            _renderer = GetComponent<SpriteRenderer>();

            TunnelSettings settings = tunnel.Settings;
            _width = settings.Length;
            _height = settings.Height;
            _cellSize = settings.CellSize;
            _origin = tunnel.transform.position;

            _texture = new Texture2D(_width, _height, TextureFormat.RGBA32, false);
            _texture.filterMode = FilterMode.Point;
            _texture.wrapMode = TextureWrapMode.Clamp;
            _pixels = new Color32[_width * _height];
            _revealed = new bool[_width * _height];

            _renderer.sprite = Sprite.Create(_texture, new Rect(0f, 0f, _width, _height), Vector2.zero, 1f / _cellSize);
            transform.position = new Vector3(_origin.x, _origin.y, transform.position.z);

            Cover();
        }

        public void Cover()
        {
            Array.Clear(_revealed, 0, _revealed.Length);

            for (int i = 0; i < _pixels.Length; i++)
            {
                _pixels[i] = _fogColor;
            }

            _texture.SetPixels32(_pixels);
            _texture.Apply();
            _dirty = false;
        }

        public bool IsRevealed(Vector2Int cell)
        {
            if (!IsInside(cell.x, cell.y))
            {
                return true;
            }

            return _revealed[Index(cell.x, cell.y)];
        }

        public void RevealAround(Vector2 world)
        {
            Vector2 local = (world - _origin) / _cellSize;
            float radius = _revealRadius / _cellSize;
            float radiusSquared = radius * radius;

            int minX = Mathf.Max(0, Mathf.FloorToInt(local.x - radius));
            int maxX = Mathf.Min(_width - 1, Mathf.FloorToInt(local.x + radius));
            int minY = Mathf.Max(0, Mathf.FloorToInt(local.y - radius));
            int maxY = Mathf.Min(_height - 1, Mathf.FloorToInt(local.y + radius));

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    float dx = x + 0.5f - local.x;
                    float dy = y + 0.5f - local.y;
                    if (dx * dx + dy * dy > radiusSquared)
                    {
                        continue;
                    }

                    Reveal(x, y);
                }
            }
        }

        private void Reveal(int x, int y)
        {
            int index = Index(x, y);
            if (_revealed[index])
            {
                return;
            }

            _revealed[index] = true;
            _pixels[index] = new Color32(0, 0, 0, 0);
            _dirty = true;
        }

        private void LateUpdate()
        {
            if (!_dirty)
            {
                return;
            }

            _texture.SetPixels32(_pixels);
            _texture.Apply();
            _dirty = false;
        }

        private bool IsInside(int x, int y)
        {
            return x >= 0 && x < _width && y >= 0 && y < _height;
        }

        private int Index(int x, int y)
        {
            return x + y * _width;
        }

        private void OnDestroy()
        {
            if (_renderer != null && _renderer.sprite != null)
            {
                Destroy(_renderer.sprite);
            }

            if (_texture != null)
            {
                Destroy(_texture);
            }
        }
    }
}
