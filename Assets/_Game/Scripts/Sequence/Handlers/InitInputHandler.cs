using Core;

namespace Sequences
{
    public class InitInputHandler : Handler
    {
        protected override void OnEnter()
        {
            Game.InitInput();
            Continue();
        }
    }
}
