using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TunnelDigger
{
    public class DiggerArm : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private TwoBoneIK _ik;
        [SerializeField] private DrillWheel _wheel;
        [SerializeField] private Camera _camera;

        [Title("Reach")]
        [SerializeField] private float _minReach = 0.5f;
        [SerializeField] private Vector2 _foldedOffset = new Vector2(1f, 0.3f);

        [Title("Drive")]
        [SerializeField] private float _biteSlowdown = 0.6f;

        [Title("Joint")]
        [SerializeField] private float _jointSlack = 0.05f;
        [SerializeField] private float _jointBreakForce = Mathf.Infinity;

        private Rigidbody2D _chassis;
        private DistanceJoint2D _joint;
        private Vector2 _target;

        public bool IsGrinding
        {
            get { return _wheel.IsGrinding; }
        }

        public Vector2 WheelCenter
        {
            get { return _wheel.Center; }
        }

        public void Init(Rigidbody2D chassis)
        {
            _chassis = chassis;

            if (_camera == null)
            {
                _camera = Camera.main;
            }

            _wheel.Init();
            SetupJoint();
            Fold();
        }

        public void SetWheelCollisions(bool enabled)
        {
            _wheel.SetCollisionsEnabled(enabled);
        }

        public void AimAtPointer()
        {
            _target = ClampToReach(GetPointerWorld());
        }

        public void AimFolded()
        {
            _target = GetFoldedPosition();
        }

        public void SpinWheel(float deltaTime)
        {
            _wheel.Spin(deltaTime);
        }

        public void Drive(float deltaTime)
        {
            _wheel.SetRadius(DiggerStats.Get(DiggerStat.WheelRadius));
            _joint.distance = DiggerStats.Get(DiggerStat.ArmReach) + _jointSlack;
            DriveWheel(deltaTime);
        }

        public void Grind(float deltaTime)
        {
            _wheel.Grind(DiggerStats.Get(DiggerStat.WheelDamage) * deltaTime);
        }

        public void StopGrinding()
        {
            _wheel.StopGrinding();
        }

        public void Fold()
        {
            Vector2 folded = GetFoldedPosition();
            _wheel.Teleport(folded);
            _target = folded;
            SolveIk();
        }

        private void SetupJoint()
        {
            _joint = _wheel.GetComponent<DistanceJoint2D>();
            if (_joint == null)
            {
                _joint = _wheel.gameObject.AddComponent<DistanceJoint2D>();
            }

            _joint.connectedBody = _chassis;
            _joint.autoConfigureConnectedAnchor = false;
            _joint.autoConfigureDistance = false;
            _joint.anchor = Vector2.zero;
            _joint.connectedAnchor = _chassis.transform.InverseTransformPoint(_ik.RootPosition);
            _joint.maxDistanceOnly = true;
            _joint.enableCollision = true;
            _joint.breakForce = _jointBreakForce;
        }

        private void LateUpdate()
        {
            SolveIk();
        }

        private void DriveWheel(float deltaTime)
        {
            float speed = DiggerStats.Get(DiggerStat.ArmSpeed);
            if (_wheel.IsGrinding)
            {
                speed *= _biteSlowdown;
            }

            Vector2 target = ClampToReach(_target);
            Vector2 velocity = (target - _wheel.Body.position) / deltaTime;
            _wheel.Drive(Vector2.ClampMagnitude(velocity, speed));
        }

        private void SolveIk()
        {
            float baseLength = _ik.BaseLength;
            float scale = baseLength > 0f ? DiggerStats.Get(DiggerStat.ArmReach) / baseLength : 1f;
            _ik.Solve(_wheel.transform.position, Mathf.Max(0.01f, scale));
        }

        private Vector2 ClampToReach(Vector2 point)
        {
            Vector2 root = _ik.RootPosition;
            Vector2 offset = point - root;
            float reach = DiggerStats.Get(DiggerStat.ArmReach);
            float minReach = Mathf.Min(_minReach, reach);
            float distance = offset.magnitude;

            if (distance < 0.0001f)
            {
                return root + Vector2.right * minReach;
            }

            return root + offset / distance * Mathf.Clamp(distance, minReach, reach);
        }

        private Vector2 GetFoldedPosition()
        {
            return ClampToReach(_ik.RootPosition + _foldedOffset);
        }

        private Vector2 GetPointerWorld()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || _camera == null)
            {
                return _target;
            }

            return _camera.ScreenToWorldPoint(mouse.position.ReadValue());
        }
    }
}
