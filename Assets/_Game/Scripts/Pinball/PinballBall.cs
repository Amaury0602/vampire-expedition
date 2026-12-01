using System;
using Core;
using Pooling;
using TMPro;
using UnityEngine;

namespace Pinball
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PinballBall : MonoBehaviour, IPoolable
    {
        [SerializeField] private float _maxSpeed = 20f;
        [SerializeField] private float _overspeedDecay = 5f;
        [SerializeField] private bool _useLifetime;
        [SerializeField] private int _maxHp = 5;
        [SerializeField] private float _lifetime = 5f;
        [SerializeField] private TMP_Text _hpText;

        private Rigidbody2D _body;
        private int _displayedValue = -1;
        private bool _isDead;

        public int Hp { get; private set; }
        public float RemainingLifetime { get; private set; }

        public event Action<PinballBall> HpChanged;
        public event Action<PinballBall> LifetimeChanged;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            ResetLife();
        }

        public void OnGet()
        {
            ResetLife();
        }

        public void OnRelease()
        {
        }

        private void FixedUpdate()
        {
            ClampSpeed();

            if (_useLifetime && !_isDead && IsTableActive())
            {
                SetLifetime(RemainingLifetime - Time.fixedDeltaTime);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_isDead || !IsTableActive())
            {
                return;
            }

            PinballBaseElement element = collision.collider.GetComponentInParent<PinballBaseElement>();
            if (element == null)
            {
                return;
            }

            Vector2 position = collision.contactCount > 0 ? collision.GetContact(0).point : _body.position;
            element.Contact(new PinballHit(element, this, position));

            if (!_useLifetime)
            {
                TakeDamage(element.HpCost);
            }
        }

        private void ResetLife()
        {
            _isDead = false;
            _displayedValue = -1;

            if (_useLifetime)
            {
                SetLifetime(_lifetime);
            }
            else
            {
                SetHp(_maxHp);
            }
        }

        private void ClampSpeed()
        {
            Vector2 velocity = _body.linearVelocity;
            float speed = velocity.magnitude;
            if (speed <= _maxSpeed)
            {
                return;
            }

            float t = 1f - Mathf.Exp(-_overspeedDecay * Time.fixedDeltaTime);
            float newSpeed = Mathf.Lerp(speed, _maxSpeed, t);
            _body.linearVelocity = velocity * (newSpeed / speed);
        }

        private void TakeDamage(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            SetHp(Hp - amount);
            if (Hp <= 0)
            {
                Die();
            }
        }

        private void SetHp(int hp)
        {
            Hp = Mathf.Max(0, hp);
            SetText(Hp);
            HpChanged?.Invoke(this);
        }

        private void SetLifetime(float lifetime)
        {
            RemainingLifetime = Mathf.Max(0f, lifetime);
            SetText(Mathf.CeilToInt(RemainingLifetime));
            LifetimeChanged?.Invoke(this);

            if (RemainingLifetime <= 0f)
            {
                Die();
            }
        }

        private void SetText(int value)
        {
            if (_hpText == null || value == _displayedValue)
            {
                return;
            }

            _displayedValue = value;
            _hpText.text = value.ToString();
        }

        private void Die()
        {
            if (_isDead)
            {
                return;
            }

            _isDead = true;
            Pooler.Release(gameObject);
        }

        private bool IsTableActive()
        {
            return Game.Level != null && Game.Level.Pinball != null && Game.Level.Pinball.IsActive;
        }
    }
}
