namespace TunnelDigger
{
    public static class DiggerStats
    {
        public static float Get(DiggerStat stat)
        {
            DiggerLevel level = DiggerGame.Level;
            if (level == null || level.Settings == null)
            {
                return 0f;
            }

            float value = level.Settings.GetBase(stat);

            if (DiggerGame.Upgrades != null)
            {
                value += DiggerGame.Upgrades.GetBonus(stat, level.Upgrades);
            }

            return value;
        }
    }
}
