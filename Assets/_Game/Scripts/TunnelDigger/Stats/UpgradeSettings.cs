using UnityEngine;

namespace TunnelDigger
{
    [CreateAssetMenu(menuName = "TunnelDigger/Upgrade", fileName = "UpgradeSettings")]
    public class UpgradeSettings : ScriptableObject
    {
        public string Name;
        public DiggerStat Stat;
        public float ValuePerLevel = 1f;
        public int BaseCost = 10;
        public float CostGrowth = 1.5f;
        public int MaxLevel = 10;

        public int GetCost(int level)
        {
            return Mathf.CeilToInt(BaseCost * Mathf.Pow(CostGrowth, level));
        }
    }
}
