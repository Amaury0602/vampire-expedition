using Player;

namespace TunnelDigger
{
    public class DiggerOffState : DiggerBaseState
    {
        public DiggerOffState(Digger digger) : base(digger) { }

        public override void EnterState(StateParameters parameters = null)
        {
            base.EnterState(parameters);

            Arm.StopGrinding();
            Arm.SetWheelCollisions(false);
        }

        public override void UpdateState(float dt)
        {
            base.UpdateState(dt);

            Arm.AimFolded();
        }

        public override void FixedUpdateState(float dt)
        {
            base.FixedUpdateState(dt);

            Digger.Move(0f, dt);
            Arm.Drive(dt);
        }
    }
}
