using UnityEngine;

namespace Pinball
{
    public abstract class PinballEffect : ScriptableObject
    {
        [Min(0)] public int TriggersRequired = 1;

        public abstract void Apply(PinballHit hit);

        public abstract Sprite GetIcon();
    }
}
