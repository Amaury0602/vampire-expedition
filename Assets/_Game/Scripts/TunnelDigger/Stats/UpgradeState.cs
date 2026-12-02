using System;
using System.Collections.Generic;
using Core;
using Economy;

namespace TunnelDigger
{
    public class UpgradeState
    {
        private readonly Dictionary<UpgradeSettings, int> _levels = new Dictionary<UpgradeSettings, int>();

        public event Action Changed;

        public int GetLevel(UpgradeSettings upgrade)
        {
            if (upgrade == null)
            {
                return 0;
            }

            if (_levels.TryGetValue(upgrade, out int level))
            {
                return level;
            }

            return 0;
        }

        public bool IsMaxed(UpgradeSettings upgrade)
        {
            return GetLevel(upgrade) >= upgrade.MaxLevel;
        }

        public int GetNextCost(UpgradeSettings upgrade)
        {
            return upgrade.GetCost(GetLevel(upgrade));
        }

        public bool CanBuy(UpgradeSettings upgrade)
        {
            if (upgrade == null || IsMaxed(upgrade) || Game.Economy == null)
            {
                return false;
            }

            return Game.Economy.PlayerAccount.GetAmount(CurrencyType.Gold) >= GetNextCost(upgrade);
        }

        public bool TryBuy(UpgradeSettings upgrade)
        {
            if (!CanBuy(upgrade))
            {
                return false;
            }

            if (!Game.Economy.PlayerAccount.TrySpend(CurrencyType.Gold, GetNextCost(upgrade)))
            {
                return false;
            }

            _levels[upgrade] = GetLevel(upgrade) + 1;
            Changed?.Invoke();
            return true;
        }

        public float GetBonus(DiggerStat stat, IReadOnlyList<UpgradeSettings> upgrades)
        {
            float bonus = 0f;

            for (int i = 0; i < upgrades.Count; i++)
            {
                UpgradeSettings upgrade = upgrades[i];
                if (upgrade != null && upgrade.Stat == stat)
                {
                    bonus += GetLevel(upgrade) * upgrade.ValuePerLevel;
                }
            }

            return bonus;
        }
    }
}
