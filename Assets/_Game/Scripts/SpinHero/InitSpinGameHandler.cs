using Menus;
using Sequences;

namespace SpinHero
{
    public class InitSpinGameHandler : Handler
    {
        protected override void OnEnter()
        {
            SpinGame.Init();

            MenuManager.Show<ResourcesMenu>();

            if (!SpinGame.IsInitialized)
            {
                return;
            }

            Continue();
        }
    }
}
