using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TunnelDigger
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Player : MonoBehaviour
    {
        [Title("Movement")]
        [SerializeField] private float _moveSpeed = 3f;

        [Title("Limits")]
        [SerializeField] private Transform _leftLimit;
        [SerializeField] private Transform _rightLimit;

        [Title("Interaction")]
        [SerializeField] private float _enterRange = 1.2f;

        [Title("Visual")]
        [SerializeField] private SpriteRenderer _renderer;

        private Rigidbody2D _body;

        public bool ControlsEnabled { get; private set; }

        public Digger Vehicle { get; private set; }

        public Vector2 Position
        {
            get { return _body.position; }
        }

        public bool CanEnterDigger
        {
            get { return ControlsEnabled && IsNearDigger(); }
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        public void Init()
        {
            IgnoreDiggerCollisions();
            SetControlsEnabled(false);
            DiggerGame.Input.Player.Interact.performed += OnInteractPerformed;
        }

        public void SetControlsEnabled(bool enabled)
        {
            ControlsEnabled = enabled;

            if (!enabled)
            {
                _body.linearVelocity = new Vector2(0f, _body.linearVelocity.y);
            }
        }

        public void ResetAt(Vector2 position)
        {
            Vehicle = null;
            gameObject.SetActive(true);
            _body.position = position;
            transform.position = position;
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
        }

        public void Hide()
        {
            SetControlsEnabled(false);
            gameObject.SetActive(false);
        }

        private void OnInteractPerformed(InputAction.CallbackContext context)
        {
            if (!ControlsEnabled || !IsNearDigger())
            {
                return;
            }

            EnterDigger(DiggerGame.Level.Digger);
        }

        private void EnterDigger(Digger digger)
        {
            Vehicle = digger;
            Hide();
            digger.Enter(this);
        }

        private void OnDestroy()
        {
            if (DiggerGame.Input != null)
            {
                DiggerGame.Input.Player.Interact.performed -= OnInteractPerformed;
            }
        }

        private void FixedUpdate()
        {
            if (!ControlsEnabled)
            {
                return;
            }

            float input = ReadHorizontal();
            Vector2 velocity = _body.linearVelocity;
            velocity.x = input * _moveSpeed;

            float x = _body.position.x;
            if (_leftLimit != null && x <= _leftLimit.position.x && velocity.x < 0f)
            {
                velocity.x = 0f;
                _body.position = new Vector2(_leftLimit.position.x, _body.position.y);
            }

            if (_rightLimit != null && x >= _rightLimit.position.x && velocity.x > 0f)
            {
                velocity.x = 0f;
                _body.position = new Vector2(_rightLimit.position.x, _body.position.y);
            }

            _body.linearVelocity = velocity;
            UpdateFacing(input);
        }

        private void UpdateFacing(float input)
        {
            if (_renderer == null || Mathf.Approximately(input, 0f))
            {
                return;
            }

            _renderer.flipX = input < 0f;
        }

        private bool IsNearDigger()
        {
            DiggerLevel level = DiggerGame.Level;
            if (level == null || level.Digger == null)
            {
                return false;
            }

            return Mathf.Abs(level.Digger.Position.x - _body.position.x) <= _enterRange;
        }

        private void IgnoreDiggerCollisions()
        {
            DiggerLevel level = DiggerGame.Level;
            if (level == null || level.Digger == null)
            {
                return;
            }

            Collider2D[] own = GetComponentsInChildren<Collider2D>(true);
            Collider2D[] digger = level.Digger.GetComponentsInChildren<Collider2D>(true);

            for (int i = 0; i < own.Length; i++)
            {
                for (int j = 0; j < digger.Length; j++)
                {
                    Physics2D.IgnoreCollision(own[i], digger[j], true);
                }
            }
        }

        private float ReadHorizontal()
        {
            if (DiggerGame.Input == null)
            {
                return 0f;
            }

            return DiggerGame.Input.Player.Movement.ReadValue<float>();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Vector3 position = transform.position;
            Gizmos.DrawLine(position + Vector3.left * _enterRange, position + Vector3.right * _enterRange);

            Gizmos.color = Color.red;
            if (_leftLimit != null)
            {
                Gizmos.DrawLine(_leftLimit.position + Vector3.down * 2f, _leftLimit.position + Vector3.up * 2f);
            }

            if (_rightLimit != null)
            {
                Gizmos.DrawLine(_rightLimit.position + Vector3.down * 2f, _rightLimit.position + Vector3.up * 2f);
            }
        }
    }
}
