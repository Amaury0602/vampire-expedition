using PrimeTween;
using UnityEngine;

namespace Pinball
{
    public class Bumper : PinballBaseElement
    {
        [SerializeField] private Transform _visual;
        [SerializeField] private SpriteRenderer _icon;
        [SerializeField] private Transform _mask;
        [SerializeField] private Vector2 _maskStartEndPosition;
        private float _startScale;

        public override int HpCost
        {
            get { return 1; }
        }

        protected override void Awake()
        {
            base.Awake();
            _startScale = _visual.localScale.x;

            _icon.sprite = Effects[0].GetIcon();
        }

        public override void Contact(PinballHit hit)
        {
            Bump();
            base.Contact(hit);
            _mask.localPosition = new Vector3(0, Mathf.Lerp(_maskStartEndPosition.x, _maskStartEndPosition.y, GetTriggerProgress(0)), 0);
        }

        private void Bump()
        {
            Tween.Scale(_visual.transform, _startScale, _startScale * 1.15f, 0.15f, cycles: 2, cycleMode: CycleMode.Yoyo);
        }
    }
}
