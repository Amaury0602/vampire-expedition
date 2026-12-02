using Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace SpinHero
{
    public class SpinnerLauncher : MonoBehaviour
    {
        [SerializeField] private LineRenderer _line;
        [SerializeField] private Camera _camera;
        [SerializeField] private float _maxPull = 3f;
        [SerializeField] private float _minPull = 0.3f;

        private bool _isSubscribed;
        private bool _isAiming;

        public bool IsAiming
        {
            get { return _isAiming; }
        }

        public void Init()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            Subscribe();
            HideLine();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (_isSubscribed || Game.Input == null)
            {
                return;
            }

            Game.Input.Player.Select.started += OnSelectStarted;
            Game.Input.Player.Select.canceled += OnSelectCanceled;
            Game.Input.Player.RSelect.performed += OnCancelPerformed;
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed || Game.Input == null)
            {
                return;
            }

            Game.Input.Player.Select.started -= OnSelectStarted;
            Game.Input.Player.Select.canceled -= OnSelectCanceled;
            Game.Input.Player.RSelect.performed -= OnCancelPerformed;
            _isSubscribed = false;
        }

        private void OnSelectStarted(InputAction.CallbackContext context)
        {
            Spinner spinner = GetSpinner();
            if (spinner == null || spinner.IsMoving || IsPointerOverUI())
            {
                return;
            }

            _isAiming = true;
            UpdateLine();
        }

        private void OnSelectCanceled(InputAction.CallbackContext context)
        {
            if (!_isAiming)
            {
                return;
            }

            _isAiming = false;
            HideLine();

            Spinner spinner = GetSpinner();
            if (spinner == null)
            {
                return;
            }

            Vector2 pull = GetPull(spinner);
            if (pull.magnitude < _minPull)
            {
                return;
            }

            spinner.Launch(pull.normalized);
        }

        private void OnCancelPerformed(InputAction.CallbackContext context)
        {
            if (!_isAiming)
            {
                return;
            }

            _isAiming = false;
            HideLine();
        }

        private void Update()
        {
            if (!_isAiming)
            {
                return;
            }

            UpdateLine();
        }

        private void UpdateLine()
        {
            Spinner spinner = GetSpinner();
            if (_line == null || spinner == null)
            {
                return;
            }

            Vector2 start = spinner.Position;
            Vector2 pull = GetPull(spinner);

            _line.enabled = pull.magnitude >= _minPull;
            _line.positionCount = 2;
            _line.SetPosition(0, start);
            _line.SetPosition(1, start + pull);
        }

        private Vector2 GetPull(Spinner spinner)
        {
            Vector2 pull = spinner.Position - GetPointerWorld();
            return Vector2.ClampMagnitude(pull, _maxPull);
        }

        private Vector2 GetPointerWorld()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || _camera == null)
            {
                return Vector2.zero;
            }

            return _camera.ScreenToWorldPoint(mouse.position.ReadValue());
        }

        private void HideLine()
        {
            if (_line != null)
            {
                _line.enabled = false;
            }
        }

        private static bool IsPointerOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        private static Spinner GetSpinner()
        {
            if (SpinGame.Level == null)
            {
                return null;
            }

            return SpinGame.Level.Spinner;
        }
    }
}
