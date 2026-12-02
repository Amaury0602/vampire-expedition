using Menus;
using Sequences;

namespace TunnelDigger
{
    public class InitDiggerGameHandler : Handler
    {
        protected override void OnEnter()
        {
            DiggerGame.Init();

            MenuManager.Show<ResourcesMenu>();

            if (!DiggerGame.IsInitialized)
            {
                return;
            }

            DiggerGame.StartRunLoop();
            Continue();
        }
    }
}
