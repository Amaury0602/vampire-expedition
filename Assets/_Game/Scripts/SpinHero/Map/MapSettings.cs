using System.Collections.Generic;
using UnityEngine;

namespace SpinHero
{
    [CreateAssetMenu(menuName = "SpinHero/Map Settings", fileName = "MapSettings")]
    public class MapSettings : ScriptableObject
    {
        public int Width = 30;
        public int Height = 30;
        public float CellSize = 1f;
        public int Seed;
        [Range(0f, 1f)] public float FillChance = 0.25f;
        public float EmptyRadius = 3f;
        public Block BlockPrefab;
        public BlockSettings WallBlock;
        public List<BlockWeight> Blocks = new List<BlockWeight>();
    }
}
