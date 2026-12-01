using Core;
using Economy;
using UnityEngine;

namespace Pinball
{
    [CreateAssetMenu(menuName = "Pinball/Effects/Gain Gold", fileName = "GainGoldEffect")]
    public class GainGoldEffect : PinballEffect
    {
        public float Amount = 1f;
        [SerializeField] private Sprite _icon;

        public override void Apply(PinballHit hit)
        {
            if (Game.Economy == null)
            {
                Debug.LogError("[GainGoldEffect] Game.Economy not initialized.", this);
                return;
            }

            Game.Economy.PlayerAccount.Add(CurrencyType.Gold, Amount);
        }

        public override Sprite GetIcon()
        {
            return _icon;
        }
    }
}
