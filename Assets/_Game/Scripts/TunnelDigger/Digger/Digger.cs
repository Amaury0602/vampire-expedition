using System;
using Player;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Digger : MonoBehaviour
    {
        [field: Title("References")]
        [field: SerializeField] public DiggerArm Arm { get; private set; }

        [Title("Movement")]
        [SerializeField] private float _acceleration = 8f;
        [SerializeField] private AnimationCurve _accelerationCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
        [SerializeField] private float _deceleration = 12f;
        [SerializeField] private AnimationCurve _decelerationCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

        [field: Title("States")]
        [field: SerializeField] public StateManager StateManager { get; private set; } = new StateManager();

        private Rigidbody2D _body;

        public event Action Initialized;

        public FuelTank Fuel { get; private set; } = new FuelTank();

        public Player Driver { get; private set; }

        public bool IsOn
        {
            get { return StateManager.CurrentState is DiggerOnState; }
        }

        public Vector2 Position
        {
            get { return _body.position; }
        }

        public Vector2 Velocity
        {
            get { return _body.linearVelocity; }
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        public void Init()
        {
            Arm.Init(_body);
            StateManager.AddState(new DiggerOffState(this));
            StateManager.AddState(new DiggerOnState(this));
            StateManager.Initialize<DiggerOffState>();
            Initialized?.Invoke();
        }

        public void Enter(Player driver)
        {
            Driver = driver;
            TurnOn();
            DiggerGame.Level.CameraManager.FocusDigger();
        }

        public void TurnOn()
        {
            StateManager.SetState<DiggerOnState>();
        }

        public void TurnOff()
        {
            StateManager.SetState<DiggerOffState>();
        }

        public void Refuel()
        {
            Fuel.SetMax(DiggerStats.Get(DiggerStat.FuelCapacity));
            Fuel.Fill();
        }

        public void ResetAt(Vector2 position)
        {
            Driver = null;
            _body.position = position;
            transform.position = position;
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
            Arm.Fold();
        }

        public void Move(float input, float deltaTime)
        {
            float maxSpeed = DiggerStats.Get(DiggerStat.MoveSpeed);
            Vector2 velocity = _body.linearVelocity;
            float current = velocity.x;
            float target = Mathf.Clamp(input, -1f, 1f) * maxSpeed;
            float ratio = maxSpeed > 0f ? Mathf.Clamp01(Mathf.Abs(current) / maxSpeed) : 0f;

            bool accelerating = Mathf.Abs(target) > Mathf.Abs(current) && (current == 0f || Mathf.Sign(target) == Mathf.Sign(current));
            float rate = accelerating
                ? _acceleration * _accelerationCurve.Evaluate(ratio)
                : _deceleration * _decelerationCurve.Evaluate(ratio);

            velocity.x = Mathf.MoveTowards(current, target, Mathf.Max(0f, rate) * deltaTime);
            _body.linearVelocity = velocity;
        }

        public void ConsumeFuel(float deltaTime)
        {
            float rate = DiggerStats.Get(DiggerStat.FuelIdleDrain);
            if (Arm.IsGrinding)
            {
                rate += DiggerStats.Get(DiggerStat.FuelDrillDrain);
            }

            Fuel.Lose(rate * deltaTime);
        }

        public float ReadHorizontal()
        {
            if (DiggerGame.Input == null)
            {
                return 0f;
            }

            return DiggerGame.Input.Player.Movement.ReadValue<float>();
        }

        private void Update()
        {
            StateManager.Update(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            StateManager.FixedUpdate(Time.fixedDeltaTime);
        }

        private void OnDestroy()
        {
            StateManager.ClearEvents();
        }
    }
}
