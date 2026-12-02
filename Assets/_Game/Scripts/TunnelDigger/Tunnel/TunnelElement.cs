using UnityEngine;

namespace TunnelDigger
{
    public abstract class TunnelElement : MonoBehaviour
    {
        public Vector2Int Coordinates { get; private set; }

        public void SetCoordinates(Vector2Int coordinates)
        {
            Coordinates = coordinates;
        }
    }
}
