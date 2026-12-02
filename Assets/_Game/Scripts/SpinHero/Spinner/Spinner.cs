using System;
using UnityEngine;

namespace SpinHero
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Spinner : MonoBehaviour
    {
        [field: SerializeField] public int Damage { get; private set; } = 1;
        [field: SerializeField] public int BounceCount { get; private set; } = 10;
        [field: SerializeField] public float Speed { get; private set; } = 10f;

        [SerializeField] private Transform _visual;
        [SerializeField] private float _visualSpinSpeed = 720f;
        [SerializeField] private float _slideDuration = 0.6f;

        private Rigidbody2D _body;
        private Vector2 _direction;
        private float _currentSpeed;
        private float _slideElapsed;

        public bool IsMoving { get; private set; }

        public bool IsSliding { get; private set; }

        public int RemainingBounces { get; private set; }

        public Vector2 Direction
        {
            get { return _direction; }
        }

        public Vector2 Position
        {
            get { return _body.position; }
        }

        public event Action<Spinner> Launched;
        public event Action<Spinner> Bounced;
        public event Action<Spinner> SlideStarted;
        public event Action<Spinner> Stopped;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.gravityScale = 0f;
        }

        public void Init()
        {
            Vector2 center = SpinGame.Level.Map.CenterWorld;
            _body.position = center;
            transform.position = center;
            Stop();
        }

        public void Launch(Vector2 direction)
        {
            if (IsMoving || direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            _direction = direction.normalized;
            RemainingBounces = BounceCount;
            IsMoving = true;
            IsSliding = false;
            _currentSpeed = Speed;
            ApplyVelocity();
            Launched?.Invoke(this);
        }

        public void Stop()
        {
            IsMoving = false;
            IsSliding = false;
            _currentSpeed = 0f;
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
            Stopped?.Invoke(this);
        }

        private void FixedUpdate()
        {
            if (!IsMoving)
            {
                return;
            }

            if (IsSliding)
            {
                UpdateSlide(Time.fixedDeltaTime);
                return;
            }

            ApplyVelocity();
        }

        private void StartSlide()
        {
            IsSliding = true;
            _slideElapsed = 0f;
            SlideStarted?.Invoke(this);

            if (_slideDuration <= 0f)
            {
                Stop();
            }
        }

        private void UpdateSlide(float deltaTime)
        {
            _slideElapsed += deltaTime;
            float t = Mathf.Clamp01(_slideElapsed / _slideDuration);
            _currentSpeed = Speed * (1f - t) * (1f - t);

            if (t >= 1f)
            {
                Stop();
                return;
            }

            ApplyVelocity();
        }

        private void ApplyVelocity()
        {
            _body.linearVelocity = _direction * _currentSpeed;
            _body.angularVelocity = 0f;
        }

        private void Update()
        {
            if (_visual == null || !IsMoving)
            {
                return;
            }

            float ratio = Speed > 0f ? _currentSpeed / Speed : 0f;
            _visual.Rotate(0f, 0f, -_visualSpinSpeed * ratio * Time.deltaTime);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!IsMoving || collision.contactCount == 0)
            {
                return;
            }

            if (!TryReflect(collision) || IsSliding)
            {
                return;
            }

            Block block = collision.collider.GetComponentInParent<Block>();
            if (block != null)
            {
                block.Hit(Damage);
            }

            RemainingBounces--;
            Bounced?.Invoke(this);

            if (RemainingBounces <= 0)
            {
                StartSlide();
            }
        }

        private bool TryReflect(Collision2D collision)
        {
            ContactPoint2D contact = collision.GetContact(0);
            Vector2 normal = contact.normal;

            if (Vector2.Dot(normal, _body.position - contact.point) < 0f)
            {
                normal = -normal;
            }

            if (Vector2.Dot(_direction, normal) >= 0f)
            {
                ApplyVelocity();
                return false;
            }

            _direction = Vector2.Reflect(_direction, normal).normalized;
            ApplyVelocity();
            return true;
        }
    }
}
