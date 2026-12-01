using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pinball
{
    public abstract class PinballBaseElement : MonoBehaviour
    {
        [SerializeField] private List<PinballEffect> _effects = new List<PinballEffect>();

        private int[] _triggerCounts;

        public IReadOnlyList<PinballEffect> Effects
        {
            get { return _effects; }
        }

        public virtual int HpCost
        {
            get { return 0; }
        }

        public event Action<PinballBaseElement> TriggersChanged;
        public event Action<PinballEffect, PinballHit> EffectApplied;

        protected virtual void Awake()
        {
            _triggerCounts = new int[_effects.Count];
        }

        public int GetTriggerCount(int effectIndex)
        {
            return _triggerCounts[effectIndex];
        }

        public float GetTriggerProgress(int index)
        {
            int required = _effects[index].TriggersRequired;
            if (required <= 0)
            {
                return 0f;
            }

            return (float)_triggerCounts[index] / required;
        }

        public void ResetTriggers()
        {
            Array.Clear(_triggerCounts, 0, _triggerCounts.Length);
            TriggersChanged?.Invoke(this);
        }

        public virtual void Contact(PinballHit hit)
        {
            Trigger(hit);
        }

        protected void Trigger(PinballHit hit)
        {

            for (int i = 0; i < _effects.Count; i++)
            {
                if (_effects[i] == null)
                {
                    Debug.LogError($"hmm effect {i} is null on {name}");
                    continue;
                }

                _triggerCounts[i]++;
                if (_triggerCounts[i] < _effects[i].TriggersRequired)
                    continue;

                _triggerCounts[i] = 0;
                _effects[i].Apply(hit);
                EffectApplied?.Invoke(_effects[i], hit);
            }

            TriggersChanged?.Invoke(this);
        }
    }
}
