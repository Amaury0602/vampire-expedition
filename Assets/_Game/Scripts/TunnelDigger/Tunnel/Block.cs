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

        [Title("Dig")]
        [SerializeField] private float _digAngle = 8f;
        [SerializeField] private float _digDuration = 0.06f;
        [SerializeField] private float _digInterval = 0.12f;

        [Title("Fall")]
        [SerializeField] private float _fallScale = 0.95f;
        [SerializeField] private string _fallenLayerName = "FallenBlock";

        private Rigidbody2D _body;
        private int _baseLayer;
        private int _fallenLayer;
        private Tween _digTween;
        private Vector3 _baseScale = Vector3.one;
        private float _lastDigTime = -1f;

        public BlockSettings Settings { get; private set; }

        public float Resistance { get; private set; }

        public bool IsDestroyed { get; private set; }

        private void Awake()
        {
            _baseScale = transform.localScale;
            _body = GetComponent<Rigidbody2D>();
            _baseLayer = gameObject.layer;
            _fallenLayer = LayerMask.NameToLayer(_fallenLayerName);
            if (_fallenLayer < 0)
            {
                Debug.LogWarning($"[Block] Layer '{_fallenLayerName}' not found, fallen blocks keep their layer.", this);
                _fallenLayer = _baseLayer;
            }

            SetStatic();
        }

        public void OnGet()
        {
            gameObject.layer = _baseLayer;
            SetStatic();
            ResetVisual();
            IsDestroyed = false;
        }

        public void OnRelease()
        {
            gameObject.layer = _baseLayer;
            SetStatic();
            ResetVisual();
            Settings = null;
        }

        public void Setup(BlockSettings settings, float size)
        {
            _digTween.Stop();
            transform.localRotation = Quaternion.identity;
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

        public void Push(Vector2 acceleration)
        {
            if (!IsDestroyed)
            {
                return;
            }

            _body.AddForce(acceleration * _body.mass, ForceMode2D.Force);
        }

        public void Hit(float damage)
        {
            if (IsDestroyed || Settings == null || Settings.Indestructible)
                return;

            Resistance -= damage;

            if (Resistance <= 0f)
            {
                DestroyBlock();
                return;
            }

            Dig();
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
                DiggerGame.Level.Tunnel.AddFallen(this);
            }

            Fall();
        }

        private void Fall()
        {
            _digTween.Stop();
            transform.localRotation = Quaternion.identity;
            transform.localScale = _baseScale * _fallScale;
            gameObject.layer = _fallenLayer;

            _body.bodyType = RigidbodyType2D.Dynamic;
            _body.gravityScale = 1f;
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
            _body.WakeUp();
        }

        private void SetStatic()
        {
            _body.bodyType = RigidbodyType2D.Static;
        }

        private void Dig()
        {
            if (Time.time - _lastDigTime < _digInterval)
            {
                return;
            }

            _lastDigTime = Time.time;
            _digTween.Stop();
            transform.localRotation = Quaternion.identity;
            float angle = Random.value < 0.5f ? -_digAngle : _digAngle;
            _digTween = Tween.LocalRotation(transform, Quaternion.identity, Quaternion.Euler(0f, 0f, angle), _digDuration, cycles: 2, cycleMode: CycleMode.Yoyo);
        }

        private void ResetVisual()
        {
            _digTween.Stop();
            transform.localRotation = Quaternion.identity;
            transform.localScale = _baseScale;
            _lastDigTime = -1f;
        }
    }
}
