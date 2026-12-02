using Sequences;

namespace TunnelDigger
{
    public class PrepareRunHandler : Handler
    {
        protected override void OnEnter()
        {
            DiggerLevel level = DiggerGame.Level;

            level.Digger.SetControlsEnabled(false);
            level.Tunnel.Generate();
            level.Digger.ResetAt(level.Home.position);
            level.Digger.Refuel();

            Continue();
        }
    }
}
