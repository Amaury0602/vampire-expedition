using Sequences;

namespace TunnelDigger
{
    public class PrepareRunHandler : Handler
    {
        protected override void OnEnter()
        {
            DiggerLevel level = DiggerGame.Level;

            level.Digger.TurnOff();
            level.Tunnel.Generate();
            level.Fog.Cover();
            level.Digger.ResetAt(level.DiggerStartPosition.position);
            level.Digger.Refuel();
            level.Player.ResetAt(level.PlayerSpawn.position);
            level.Player.SetControlsEnabled(false);
            level.CameraManager.FocusPlayer();
            level.CameraManager.Snap();

            Continue();
        }
    }
}
