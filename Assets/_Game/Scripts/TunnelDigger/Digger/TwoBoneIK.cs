using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    public class TwoBoneIK : MonoBehaviour
    {
        [Title("Bones")]
        [SerializeField] private Transform _root;
        [SerializeField] private Transform _upper;
        [SerializeField] private Transform _lower;

        [Title("Lengths")]
        [SerializeField] private float _upperLength = 1.2f;
        [SerializeField] private float _lowerLength = 1.2f;

        [Title("Bend")]
        [SerializeField] private bool _flipBend;

        public float BaseLength
        {
            get { return _upperLength + _lowerLength; }
        }

        public Vector2 RootPosition
        {
            get { return _root.position; }
        }

        public void Solve(Vector2 target, float lengthScale)
        {
            if (_root == null)
            {
                return;
            }

            Vector2 root = _root.position;
            float upper = _upperLength * lengthScale;
            float lower = _lowerLength * lengthScale;

            Vector2 toTarget = target - root;
            float minDistance = Mathf.Abs(upper - lower) + 0.001f;
            float maxDistance = upper + lower - 0.001f;
            float distance = Mathf.Clamp(toTarget.magnitude, minDistance, maxDistance);
            Vector2 direction = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : Vector2.right;

            float baseAngle = Mathf.Atan2(direction.y, direction.x);
            float cosRoot = (upper * upper + distance * distance - lower * lower) / (2f * upper * distance);
            float rootOffset = Mathf.Acos(Mathf.Clamp(cosRoot, -1f, 1f));

            float bendSign = _flipBend ? -1f : 1f;
            Vector2 elbow = root + AngleToVector(baseAngle + bendSign * rootOffset) * upper;
            Vector2 end = root + direction * distance;

            PlaceBone(_upper, root, elbow, lengthScale);
            PlaceBone(_lower, elbow, end, lengthScale);
        }

        private void PlaceBone(Transform bone, Vector2 from, Vector2 to, float lengthScale)
        {
            if (bone == null)
            {
                return;
            }

            Vector2 delta = to - from;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            bone.SetPositionAndRotation(from, Quaternion.Euler(0f, 0f, angle));
            bone.localScale = new Vector3(lengthScale, 1f, 1f);
        }

        private Vector2 AngleToVector(float radians)
        {
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        private void OnDrawGizmosSelected()
        {
            if (_root == null)
            {
                return;
            }

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(_root.position, BaseLength);
        }
    }
}
