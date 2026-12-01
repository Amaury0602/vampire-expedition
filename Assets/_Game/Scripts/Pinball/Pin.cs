using Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Pinball
{
    public enum PinSide
    {
        Left,
        Right
    }

    [RequireComponent(typeof(Rigidbody2D))]
    public class Pin : PinballBaseElement
    {
        [SerializeField] private Transform _centerOfMassPoint;
        [SerializeField] private PinSide _side;
        [SerializeField] private float _stroke = 50f;
        [SerializeField] private float _speed = 1800f;

        private Rigidbody2D _body;
        private Vector2 _pivot;
        private Vector2 _localPivot;
        private float _restAngle;
        private float _angle;
        private bool _isPressed;

        protected override void Awake()
        {
            base.Awake();
            _body = GetComponent<Rigidbody2D>();
            _restAngle = _body.rotation;
            _angle = _restAngle;
            _pivot = _centerOfMassPoint.position;
            _localPivot = Rotate(_pivot - _body.position, -_restAngle);
            _body.centerOfMass = _localPivot;
        }

        private void OnEnable()
        {
            InputAction action = GetAction();
            action.started += OnPressed;
            action.canceled += OnReleased;
        }

        private void OnDisable()
        {
            _isPressed = false;

            InputAction action = GetAction();
            if (action == null)
            {
                return;
            }

            action.started -= OnPressed;
            action.canceled -= OnReleased;
        }

        private void OnPressed(InputAction.CallbackContext context)
        {
            _isPressed = true;
        }

        private void OnReleased(InputAction.CallbackContext context)
        {
            _isPressed = false;
        }

        private void FixedUpdate()
        {
            if (Game.Level == null || Game.Level.Pinball == null || !Game.Level.Pinball.IsActive)
            {
                return;
            }

            float target = _isPressed ? _restAngle + GetSignedStroke() : _restAngle;
            _angle = Mathf.MoveTowards(_angle, target, _speed * Time.fixedDeltaTime);

            Vector2 position = _pivot - Rotate(_localPivot, _angle);
            _body.MovePositionAndRotation(position, _angle);
        }

        private InputAction GetAction()
        {
            return Game.Input.Player.Select;
        }

        private float GetSignedStroke()
        {
            if (_side == PinSide.Left)
                return _stroke;

            return -_stroke;
        }

        private static Vector2 Rotate(Vector2 vector, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
        }
    }
}
