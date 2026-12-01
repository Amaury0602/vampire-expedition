using System;
using Core;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Pinball
{
    [RequireComponent(typeof(Collider2D))]
    public class BuyBallButton : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private Transform _visual;
        [SerializeField] private float _pressDuration = 0.08f;

        private float _restY;
        private Tween _pressTween;

        public event Action Pressed;

        private void Awake()
        {
            _restY = _visual.localPosition.y;
        }

        private void OnDisable()
        {
            _pressTween.Stop();
            Vector3 position = _visual.localPosition;
            position.y = _restY;
            _visual.localPosition = position;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || !CanPress())
            {
                return;
            }
            _pressTween.Stop();
            _pressTween = Tween.LocalPositionY(_visual, _restY, 0f, _pressDuration, cycles: 2, cycleMode: CycleMode.Yoyo);
            Pressed?.Invoke();
        }

        private bool CanPress()
        {
            return Game.Level != null && Game.Level.Pinball != null && Game.Level.Pinball.IsActive;
        }
    }
}
