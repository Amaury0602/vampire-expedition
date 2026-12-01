using UnityEngine;

namespace Pinball
{
    public struct PinballHit
    {
        public PinballBaseElement Element;
        public PinballBall Ball;
        public Vector2 Position;

        public PinballHit(PinballBaseElement element, PinballBall ball, Vector2 position)
        {
            Element = element;
            Ball = ball;
            Position = position;
        }
    }
}
