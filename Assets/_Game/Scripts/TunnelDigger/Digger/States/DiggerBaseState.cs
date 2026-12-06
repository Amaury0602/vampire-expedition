using Player;

namespace TunnelDigger
{
    public abstract class DiggerBaseState : BaseState
    {
        protected readonly Digger Digger;

        protected DiggerArm Arm
        {
            get { return Digger.Arm; }
        }

        protected DiggerBaseState(Digger digger)
        {
            Digger = digger;
        }
    }
}
