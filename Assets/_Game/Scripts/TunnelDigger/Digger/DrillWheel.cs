using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(DrillSparks))]
    public class DrillWheel : MonoBehaviour
    {
        [Title("Visual")]
        [SerializeField] private Transform _visual;
        [SerializeField] private float _spinSpeed = 1080f;
        [SerializeField] private float _grindShake = 0.04f;

        [Title("Grinding")]
        [SerializeField] private LayerMask _blockMask;
        [SerializeField] private float _damageMargin = 0.1f;

        [Title("Eject")]
        [SerializeField] private CircleCollider2D _innerCollider;
        [SerializeField, Range(0.05f, 1f)] private float _innerRatio = 0.6f;
        [SerializeField] private LayerMask _fallenMask;
        [SerializeField] private float _ejectAcceleration = 30f;

        private readonly List<Collider2D> _hits = new List<Collider2D>();
        private DrillSparks _sparks;
        private Rigidbody2D _body;
        private CircleCollider2D _collider;
        private ContactFilter2D _filter;
        private Vector3 _visualRestPosition;
        private Vector3 _visualBaseScale = Vector3.one;
        private float _visualBaseRadius = 0.5f;

        public Rigidbody2D Body
        {
            get { return _body; }
        }

        public bool IsGrinding { get; private set; }

        public Vector2 Center
        {
            get { return _collider.transform.TransformPoint(_collider.offset); }
        }

        public float Radius
        {
            get { return _collider.radius * GetScale(); }
        }

        public float InnerRadius
        {
            get { return Radius * _innerRatio; }
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _collider = GetComponent<CircleCollider2D>();
            _sparks = GetComponent<DrillSparks>();

            if (_visual != null)
            {
                _visualRestPosition = _visual.localPosition;
                _visualBaseScale = _visual.localScale;
            }

            _visualBaseRadius = Mathf.Max(0.0001f, Radius);
        }

        public void Init()
        {
            _filter = new ContactFilter2D();
            _filter.useLayerMask = true;
            _filter.layerMask = _blockMask | _fallenMask;
            _filter.useTriggers = true;

            transform.SetParent(null, true);
            _body.bodyType = RigidbodyType2D.Dynamic;
            _body.gravityScale = 0f;
            _body.freezeRotation = true;
            _body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;

            _sparks.Init();
        }

        public void SetCollisionsEnabled(bool enabled)
        {
            _collider.enabled = enabled;

            if (_innerCollider != null)
            {
                _innerCollider.enabled = enabled;
            }
        }

        public void Spin(float deltaTime)
        {
            if (_visual == null)
            {
                return;
            }

            _visual.Rotate(0f, 0f, -_spinSpeed * deltaTime);
        }

        public void Teleport(Vector2 position)
        {
            _body.position = position;
            transform.position = position;
            _body.linearVelocity = Vector2.zero;
            IsGrinding = false;
        }

        public void Drive(Vector2 velocity)
        {
            _body.linearVelocity = velocity;
        }

        public void SetRadius(float radius)
        {
            radius = Mathf.Max(0.01f, radius);
            _collider.radius = radius / GetScale();

            if (_innerCollider != null)
            {
                _innerCollider.radius = radius * _innerRatio / GetScale(_innerCollider.transform);
            }

            if (_visual != null)
            {
                _visual.localScale = _visualBaseScale * (radius / _visualBaseRadius);
            }
        }

        public void Grind(float damage)
        {
            IsGrinding = false;

            Vector2 center = Center;
            float innerReach = InnerRadius + _damageMargin;
            float innerReachSquared = innerReach * innerReach;

            _sparks.BeginContacts(center);
            _hits.Clear();
            Physics2D.OverlapCircle(center, Radius + _damageMargin, _filter, _hits);

            for (int i = 0; i < _hits.Count; i++)
            {
                Collider2D hit = _hits[i];
                Block block = hit.GetComponentInParent<Block>();
                if (block == null)
                {
                    continue;
                }

                Vector2 point = hit.ClosestPoint(center);

                if (block.IsDestroyed)
                {
                    if ((point - center).sqrMagnitude <= innerReachSquared)
                    {
                        block.Push(GetTangent(center, block.transform.position) * _ejectAcceleration);
                    }

                    continue;
                }

                IsGrinding = true;
                _sparks.AddContact(point);
                block.Hit(damage);
            }

            _sparks.EndContacts();
        }

        public void StopGrinding()
        {
            IsGrinding = false;
            _sparks.Stop();
        }

        private void LateUpdate()
        {
            if (_visual == null)
            {
                return;
            }

            Vector3 shake = Vector3.zero;
            if (IsGrinding && _grindShake > 0f)
            {
                shake = Random.insideUnitCircle * _grindShake;
            }

            _visual.localPosition = _visualRestPosition + shake;
        }

        public static Vector2 GetTangent(Vector2 center, Vector2 point)
        {
            Vector2 offset = point - center;
            if (offset.sqrMagnitude < 0.0001f)
            {
                return Vector2.up;
            }

            Vector2 tangent = new Vector2(offset.y, -offset.x);
            return tangent.normalized;
        }

        private float GetScale()
        {
            return GetScale(transform);
        }

        private static float GetScale(Transform target)
        {
            Vector3 scale = target.lossyScale;
            return Mathf.Max(0.0001f, Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y)));
        }

        private void OnDrawGizmosSelected()
        {
            CircleCollider2D circle = _collider != null ? _collider : GetComponent<CircleCollider2D>();
            if (circle == null)
            {
                return;
            }

            Gizmos.color = Color.red;
            Vector3 center = circle.transform.TransformPoint(circle.offset);
            Vector3 scale = circle.transform.lossyScale;
            float radius = circle.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
            Gizmos.DrawWireSphere(center, radius + _damageMargin);
        }
    }
}
