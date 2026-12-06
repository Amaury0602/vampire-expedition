using System.Collections.Generic;
using Pooling;
using UnityEngine;

namespace Fx
{
    public class FxManager : MonoBehaviour
    {
        [SerializeField] private List<PooledFx> _prefabs = new List<PooledFx>();

        private readonly Dictionary<FxId, PooledFx> _fx = new Dictionary<FxId, PooledFx>();

        public void Init()
        {
            _fx.Clear();

            for (int i = 0; i < _prefabs.Count; i++)
            {
                PooledFx prefab = _prefabs[i];
                if (prefab == null)
                {
                    continue;
                }

                if (_fx.ContainsKey(prefab.Id))
                {
                    Debug.LogWarning($"[FxManager] Init : duplicate {prefab.Id} ({prefab.name}).", this);
                    continue;
                }

                _fx[prefab.Id] = prefab;
                Pooler.SetPool(prefab, prefab.Prewarm);
            }
        }

        public PooledFx Get(FxId id)
        {
            if (!_fx.TryGetValue(id, out PooledFx prefab))
            {
                Debug.LogWarning($"[FxManager] Get : no prefab for {id}.", this);
                return null;
            }

            return prefab.Get();
        }

        public PooledFx Play(FxId id, Vector2 position)
        {
            return Play(id, position, Quaternion.identity);
        }

        public PooledFx Play(FxId id, Vector2 position, Quaternion rotation)
        {
            if (!_fx.TryGetValue(id, out PooledFx prefab))
            {
                Debug.LogWarning($"[FxManager] Play : no prefab for {id}.", this);
                return null;
            }

            PooledFx fx = prefab.Get(position, rotation);
            fx.Play();
            return fx;
        }
    }
}
