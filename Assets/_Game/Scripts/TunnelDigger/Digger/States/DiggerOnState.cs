using Player;

namespace TunnelDigger
{
    public class DiggerOnState : DiggerBaseState
    {
        public DiggerOnState(Digger digger) : base(digger) { }

        public override void EnterState(StateParameters parameters = null)
        {
            base.EnterState(parameters);

            Arm.SetWheelCollisions(true);
        }

        public override void UpdateState(float dt)
        {
            base.UpdateState(dt);

            Arm.AimAtPointer();
            Arm.SpinWheel(dt);
        }

        public override void FixedUpdateState(float dt)
        {
            base.FixedUpdateState(dt);

            Digger.Move(Digger.ReadHorizontal(), dt);
            Arm.Drive(dt);
            Arm.Grind(dt);
            DiggerGame.Level.Fog.RevealAround(Arm.WheelCenter);
            Digger.ConsumeFuel(dt);
        }
    }
}
