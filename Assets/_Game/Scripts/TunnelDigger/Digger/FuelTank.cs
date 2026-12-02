using System;
using Stats;
using UnityEngine;

namespace TunnelDigger
{
    public class FuelTank : IStatPool
    {
        public float Current { get; private set; }

        public float Max { get; private set; }

        public bool IsEmpty
        {
            get { return Current <= 0f; }
        }

        public bool IsFull
        {
            get { return Current >= Max; }
        }

        public float Ratio
        {
            get { return Max > 0f ? Current / Max : 0f; }
        }

        public event Action<float, float> Changed;
        public event Action Emptied;

        public void SetMax(float max)
        {
            Max = Mathf.Max(0f, max);
            SetCurrent(Mathf.Min(Current, Max));
        }

        public void Fill()
        {
            SetCurrent(Max);
        }

        public void Empty()
        {
            SetCurrent(0f);
        }

        public void Gain(float amount)
        {
            if (amount <= 0f)
            {
                return;
            }

            SetCurrent(Current + amount);
        }

        public void Lose(float amount)
        {
            if (amount <= 0f || IsEmpty)
            {
                return;
            }

            SetCurrent(Current - amount);
        }

        private void SetCurrent(float value)
        {
            bool wasEmpty = IsEmpty;
            Current = Mathf.Clamp(value, 0f, Max);
            Changed?.Invoke(Current, Max);

            if (!wasEmpty && IsEmpty)
            {
                Emptied?.Invoke();
            }
        }
    }
}
