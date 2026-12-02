using Sequences;

namespace TunnelDigger
{
    public class RunHandler : Handler
    {
        private FuelTank _fuel;

        protected override void OnEnter()
        {
            DiggerLevel level = DiggerGame.Level;
            _fuel = level.Digger.Fuel;
            _fuel.Emptied += OnFuelEmptied;
            level.Digger.SetControlsEnabled(true);
        }

        protected override void OnExit()
        {
            if (_fuel != null)
            {
                _fuel.Emptied -= OnFuelEmptied;
                _fuel = null;
            }
        }

        private void OnFuelEmptied()
        {
            DiggerLevel level = DiggerGame.Level;
            level.Digger.SetControlsEnabled(false);
            DiggerGame.RegisterDistance(level.Tunnel.GetDistance(level.Digger.Position.x));
            Continue();
        }
    }
}
