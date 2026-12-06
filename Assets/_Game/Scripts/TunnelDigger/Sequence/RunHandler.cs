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
            level.Player.SetControlsEnabled(true);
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
            DiggerGame.Level.Digger.TurnOff();
            Continue();
        }
    }
}
