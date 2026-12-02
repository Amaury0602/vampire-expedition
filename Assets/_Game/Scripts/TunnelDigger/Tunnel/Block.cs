using Core;
using Economy;
using Pooling;
using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    public class Block : TunnelElement, IPoolable
    {
        [Title("References")]
        [SerializeField] private SpriteRenderer _renderer;

        [Title("Punch")]
        [SerializeField] private float _punchScale = 0.85f;
        [SerializeField] private float _punchDuration = 0.06f;
        [SerializeField] private float _punchInterval = 0.12f;

        private Tween _punchTween;
        private Vector3 _baseScale = Vector3.one;
        private float _lastPunchTime = -1f;

        public BlockSettings Settings { get; private set; }

        public float Resistance { get; private set; }

        public bool IsDestroyed { get; private set; }

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        public void OnGet()
        {
            ResetVisual();
            IsDestroyed = false;
        }

        public void OnRelease()
        {
            ResetVisual();
            Settings = null;
        }

        public void Setup(BlockSettings settings, float size)
        {
            _punchTween.Stop();
            _baseScale = Vector3.one * size;
            transform.localScale = _baseScale;

            Settings = settings;
            Resistance = settings.Resistance;
            IsDestroyed = false;

            if (_renderer != null)
            {
                _renderer.color = settings.Color;
            }
        }

        public void Hit(float damage)
        {
            if (IsDestroyed || Settings == null || Settings.Indestructible)
            {
                return;
            }

            Resistance -= damage;

            if (Resistance <= 0f)
            {
                DestroyBlock();
                return;
            }

            Punch();
        }

        private void DestroyBlock()
        {
            IsDestroyed = true;

            if (Settings.Gold > 0 && Game.Economy != null)
            {
                Game.Economy.PlayerAccount.Add(CurrencyType.Gold, Settings.Gold);
            }

            if (DiggerGame.Level != null && DiggerGame.Level.Tunnel != null)
            {
                DiggerGame.Level.Tunnel.Remove(this);
            }

            this.Release();
        }

        private void Punch()
        {
            if (Time.time - _lastPunchTime < _punchInterval)
            {
                return;
            }

            _lastPunchTime = Time.time;
            _punchTween.Stop();
            transform.localScale = _baseScale;
            _punchTween = Tween.Scale(transform, _baseScale, _baseScale * _punchScale, _punchDuration, cycles: 2, cycleMode: CycleMode.Yoyo);
        }

        private void ResetVisual()
        {
            _punchTween.Stop();
            transform.localScale = _baseScale;
            _lastPunchTime = -1f;
        }
    }
}
