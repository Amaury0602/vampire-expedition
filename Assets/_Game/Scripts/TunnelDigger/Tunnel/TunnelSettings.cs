using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    [CreateAssetMenu(menuName = "TunnelDigger/Tunnel Settings", fileName = "TunnelSettings")]
    public class TunnelSettings : ScriptableObject
    {
        [Title("Grid")]
        public int Length = 150;
        public int Height = 9;
        public float CellSize = 1f;
        public int Seed;

        [Title("Blocks")]
        public Block BlockPrefab;
        public BlockSettings Bedrock;
        public bool BedrockCeiling;
        public bool BedrockEndWall = true;

        [Title("Layers")]
        public List<TunnelLayer> Layers = new List<TunnelLayer>();
    }
}
