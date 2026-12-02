using UnityEngine;

namespace TunnelDigger
{
    [CreateAssetMenu(menuName = "TunnelDigger/Block", fileName = "BlockSettings")]
    public class BlockSettings : ScriptableObject
    {
        public string Name;
        public Color Color = Color.white;
        public bool Indestructible;
        public float Resistance = 1f;
        public int Gold;
    }
}
