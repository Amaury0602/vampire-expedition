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

        [field: Title("States")]
        [field: SerializeField] public StateManager StateManager { get; private set; } = new StateManager();

        private Rigidbody2D _body;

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

        public void Move(float input)
        {
            Vector2 velocity = _body.linearVelocity;
            velocity.x = input * DiggerStats.Get(DiggerStat.MoveSpeed);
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
