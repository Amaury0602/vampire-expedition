using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TunnelDigger
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Digger : MonoBehaviour
    {
        [field: Title("References")]
        [field: SerializeField] public DiggerArm Arm { get; private set; }

        [Title("Ground Check")]
        [SerializeField] private LayerMask _groundMask;
        [SerializeField] private Vector2 _groundCheckOffset = new Vector2(0f, -0.5f);
        [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.8f, 0.1f);

        private Rigidbody2D _body;
        private bool _hopRequested;

        public bool ControlsEnabled { get; private set; }

        public FuelTank Fuel { get; private set; } = new FuelTank();

        public Vector2 Position
        {
            get { return _body.position; }
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        public void Init()
        {
            Arm.Init(this, _body);
            SetControlsEnabled(false);
        }

        public void Refuel()
        {
            Fuel.SetMax(DiggerStats.Get(DiggerStat.FuelCapacity));
            Fuel.Fill();
        }

        public void SetControlsEnabled(bool enabled)
        {
            ControlsEnabled = enabled;
            _hopRequested = false;

            if (!enabled)
            {
                _body.linearVelocity = new Vector2(0f, _body.linearVelocity.y);
            }
        }

        public void ResetAt(Vector2 position)
        {
            _body.position = position;
            transform.position = position;
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
            Arm.Fold();
        }

        public bool IsGrounded()
        {
            Vector2 center = _body.position + _groundCheckOffset;
            return Physics2D.OverlapBox(center, _groundCheckSize, 0f, _groundMask) != null;
        }

        private void Update()
        {
            if (!ControlsEnabled)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            {
                _hopRequested = true;
            }
        }

        private void FixedUpdate()
        {
            if (!ControlsEnabled)
                return;

            Vector2 velocity = _body.linearVelocity;
            velocity.x = ReadHorizontal() * DiggerStats.Get(DiggerStat.MoveSpeed);

            if (_hopRequested)
            {
                _hopRequested = false;

                if (IsGrounded())
                {
                    velocity.y = DiggerStats.Get(DiggerStat.HopForce);
                }
            }

            _body.linearVelocity = velocity;
            ConsumeFuel(Time.fixedDeltaTime);
        }

        private void ConsumeFuel(float deltaTime)
        {
            float rate = DiggerStats.Get(DiggerStat.FuelIdleDrain);
            if (Arm.IsGrinding)
            {
                rate += DiggerStats.Get(DiggerStat.FuelDrillDrain);
            }

            Fuel.Lose(rate * deltaTime);
        }

        private float ReadHorizontal()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return 0f;
            }

            float value = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                value -= 1f;
            }

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                value += 1f;
            }

            return value;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Vector3 center = (Vector2)transform.position + _groundCheckOffset;
            Gizmos.DrawWireCube(center, _groundCheckSize);
        }
    }
}
