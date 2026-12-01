using Core;
using Menus;

namespace Sequences
{
    public class InitGameHandler : Handler
    {
        protected override void OnEnter()
        {
            Game.Init();

            MenuManager.Show<ResourcesMenu>();

            if (Game.Economy.PlayerAccount.GetAmount(Economy.CurrencyType.Gold) < 3)
                Game.Economy.PlayerAccount.Add(Economy.CurrencyType.Gold, 3);


            if (!Game.IsInitialized)
                return;

            Continue();
        }
    }
}
