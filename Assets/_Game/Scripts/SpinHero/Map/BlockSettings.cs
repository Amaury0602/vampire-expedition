using UnityEngine;

namespace SpinHero
{
    [CreateAssetMenu(menuName = "SpinHero/Block", fileName = "BlockSettings")]
    public class BlockSettings : ScriptableObject
    {
        public string Name;
        public Color Color = Color.white;
        public bool Indestructible;
        public int Resistance = 1;
        public int Gold;
    }
}
