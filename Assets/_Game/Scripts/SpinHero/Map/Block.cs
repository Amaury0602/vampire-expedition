using Core;
using Economy;
using Pooling;
using PrimeTween;
using UnityEngine;

namespace SpinHero
{
    public class Block : MapElement, IPoolable
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private float _punchScale = 1.15f;
        [SerializeField] private float _punchDuration = 0.08f;

        private Tween _punchTween;
        private Vector3 _baseScale = Vector3.one;
        private bool _isDestroyed;

        public BlockSettings Settings { get; private set; }

        public int Resistance { get; private set; }

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        public void OnGet()
        {
            ResetVisual();
            _isDestroyed = false;
        }

        public void OnRelease()
        {
            ResetVisual();
            Settings = null;
        }

        public void Setup(BlockSettings settings)
        {
            Settings = settings;
            Resistance = settings.Resistance;
            _isDestroyed = false;

            if (_renderer != null)
            {
                _renderer.color = settings.Color;
            }
        }

        public void Hit(int damage)
        {
            if (_isDestroyed || Settings == null || Settings.Indestructible)
            {
                return;
            }

            Resistance -= damage;

            if (Resistance <= 0)
            {
                DestroyBlock();
                return;
            }

            Punch();
        }

        private void DestroyBlock()
        {
            _isDestroyed = true;

            if (Settings.Gold > 0 && Game.Economy != null)
            {
                Game.Economy.PlayerAccount.Add(CurrencyType.Gold, Settings.Gold);
            }

            if (SpinGame.Level != null && SpinGame.Level.Map != null)
            {
                SpinGame.Level.Map.Remove(this);
            }

            this.Release();
        }

        private void Punch()
        {
            _punchTween.Stop();
            transform.localScale = _baseScale;
            _punchTween = Tween.Scale(transform, _baseScale, _baseScale * _punchScale, _punchDuration, cycles: 2, cycleMode: CycleMode.Yoyo);
        }

        private void ResetVisual()
        {
            _punchTween.Stop();
            transform.localScale = _baseScale;
        }
    }
}
