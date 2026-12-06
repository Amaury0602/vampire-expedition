using Fx;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    public class DrillSparks : MonoBehaviour
    {
        [Title("Sparks")]
        [SerializeField] private int _count = 3;

        private PooledFx[] _sparks;
        private Vector2[] _points;
        private float[] _distances;
        private int _contactCount;
        private Vector2 _center;

        public void Init()
        {
            int count = Mathf.Max(0, _count);
            _sparks = new PooledFx[count];
            _points = new Vector2[count];
            _distances = new float[count];

            for (int i = 0; i < count; i++)
            {
                _sparks[i] = DiggerGame.Level.FxManager.Get(FxId.Spark);
                if (_sparks[i] != null)
                {
                    _sparks[i].Stop(true);
                }
            }
        }

        public void BeginContacts(Vector2 center)
        {
            _center = center;
            _contactCount = 0;
        }

        public void AddContact(Vector2 point)
        {
            int capacity = _points.Length;
            if (capacity == 0)
            {
                return;
            }

            float distance = (point - _center).sqrMagnitude;
            int index = _contactCount;

            if (_contactCount == capacity)
            {
                if (distance >= _distances[capacity - 1])
                {
                    return;
                }

                index = capacity - 1;
            }
            else
            {
                _contactCount++;
            }

            while (index > 0 && _distances[index - 1] > distance)
            {
                _points[index] = _points[index - 1];
                _distances[index] = _distances[index - 1];
                index--;
            }

            _points[index] = point;
            _distances[index] = distance;
        }

        public void EndContacts()
        {
            for (int i = 0; i < _sparks.Length; i++)
            {
                PooledFx spark = _sparks[i];
                if (spark == null)
                {
                    continue;
                }

                if (i >= _contactCount)
                {
                    spark.Stop(false);
                    continue;
                }

                Vector2 point = _points[i];
                Quaternion rotation = Quaternion.FromToRotation(Vector3.up, GetDirection(point));
                spark.transform.SetPositionAndRotation(point, rotation);
                spark.Emit();
            }
        }

        public void Stop()
        {
            _contactCount = 0;

            if (_sparks == null)
            {
                return;
            }

            for (int i = 0; i < _sparks.Length; i++)
            {
                if (_sparks[i] != null)
                {
                    _sparks[i].Stop(false);
                }
            }
        }

        private Vector2 GetDirection(Vector2 point)
        {
            Vector2 offset = point - _center;
            if (offset.sqrMagnitude < 0.0001f)
            {
                return Vector2.up;
            }

            Vector2 tangent = new Vector2(offset.y, -offset.x);
            return tangent.normalized;
        }
    }
}
