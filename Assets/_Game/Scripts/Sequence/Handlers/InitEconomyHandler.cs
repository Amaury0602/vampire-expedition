using Core;
using Economy;

namespace Sequences
{
    public class InitEconomyHandler : Handler
    {
        private readonly EconomySettings _settings;

        public InitEconomyHandler(EconomySettings settings)
        {
            _settings = settings;
        }

        protected override void OnEnter()
        {
            Game.InitEconomy(_settings);

            if (Game.Economy == null)
            {
                return;
            }

            Continue();
        }
    }
}
