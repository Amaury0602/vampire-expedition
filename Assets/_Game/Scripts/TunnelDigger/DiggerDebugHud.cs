using Core;
using Economy;
using UnityEngine;

namespace TunnelDigger
{
    public class DiggerDebugHud : MonoBehaviour
    {
        [SerializeField] private int _fontSize = 22;

        private GUIStyle _style;

        private void OnGUI()
        {
            DiggerLevel level = DiggerGame.Level;
            if (level == null || level.Digger == null || level.Tunnel == null)
            {
                return;
            }

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label);
                _style.fontSize = _fontSize;
                _style.normal.textColor = Color.white;
            }

            FuelTank fuel = level.Digger.Fuel;
            float distance = level.Tunnel.GetDistance(level.Digger.Position.x);
            float gold = Game.Economy != null ? Game.Economy.PlayerAccount.GetAmount(CurrencyType.Gold) : 0f;

            GUILayout.BeginArea(new Rect(20f, 20f, 400f, 200f));
            GUILayout.Label($"Fuel : {fuel.Current:0.0} / {fuel.Max:0.0}", _style);
            GUILayout.Label($"Distance : {distance:0.0}", _style);
            GUILayout.Label($"Gold : {gold:0}", _style);
            GUILayout.Label($"Grinding : {level.Digger.Arm.IsGrinding}", _style);

            if (level.Player != null && level.Player.CanEnterDigger)
            {
                GUILayout.Label("[E] Enter digger", _style);
            }
            GUILayout.EndArea();
        }
    }
}
