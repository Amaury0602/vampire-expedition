using Sirenix.OdinInspector;
using Unity.Cinemachine;
using UnityEngine;

namespace TunnelDigger
{
    public class CameraManager : MonoBehaviour
    {
        [Title("Cameras")]
        [SerializeField] private CinemachineCamera _playerCamera;
        [SerializeField] private CinemachineCamera _diggerCamera;

        [Title("Priorities")]
        [SerializeField] private int _livePriority = 10;
        [SerializeField] private int _idlePriority = 0;

        public void Init()
        {
            DiggerLevel level = DiggerGame.Level;
            _playerCamera.Follow = level.Player.transform;
            _diggerCamera.Follow = level.Digger.transform;
            FocusPlayer();
        }

        public void FocusPlayer()
        {
            SetLive(_playerCamera, _diggerCamera);
        }

        public void FocusDigger()
        {
            SetLive(_diggerCamera, _playerCamera);
        }

        public void Snap()
        {
            _playerCamera.PreviousStateIsValid = false;
            _diggerCamera.PreviousStateIsValid = false;
        }

        private void SetLive(CinemachineCamera live, CinemachineCamera idle)
        {
            live.Priority = _livePriority;
            idle.Priority = _idlePriority;
        }
    }
}
