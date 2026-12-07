using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    public class DiggerAnimator : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        [Title("References")]
        [SerializeField] private Digger _digger;
        [SerializeField] private Animator _animator;

        [Title("Speed")]
        [SerializeField] private float _deadZone = 0.05f;

        private DiggerOnState _onState;
        private DiggerOffState _offState;

        private void Awake()
        {
            _digger.Initialized += OnDiggerInitialized;
        }

        private void OnDiggerInitialized()
        {
            _onState = _digger.StateManager.GetState<DiggerOnState>();
            _offState = _digger.StateManager.GetState<DiggerOffState>();

            _onState.Updated += OnStateUpdated;
            _offState.Updated += OnStateUpdated;

            SetSpeed(0f);
        }

        private void OnStateUpdated()
        {
            float maxSpeed = DiggerStats.Get(DiggerStat.MoveSpeed);
            float velocity = _digger.Velocity.x;

            if (maxSpeed <= 0f || Mathf.Abs(velocity) < _deadZone)
            {
                SetSpeed(0f);
                return;
            }

            SetSpeed(Mathf.Clamp(velocity / maxSpeed, -1f, 1f));
        }

        private void SetSpeed(float speed)
        {
            if (_animator != null)
            {
                _animator.SetFloat(SpeedHash, speed);
            }
        }

        private void OnDestroy()
        {
            if (_digger != null)
            {
                _digger.Initialized -= OnDiggerInitialized;
            }

            if (_onState != null)
            {
                _onState.Updated -= OnStateUpdated;
            }

            if (_offState != null)
            {
                _offState.Updated -= OnStateUpdated;
            }
        }
    }
}
