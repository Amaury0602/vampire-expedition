using UnityEngine;

namespace SpinHero
{
    public abstract class MapElement : MonoBehaviour
    {
        public Vector2Int Coordinates { get; private set; }

        public void SetCoordinates(Vector2Int coordinates)
        {
            Coordinates = coordinates;
        }
    }
}
