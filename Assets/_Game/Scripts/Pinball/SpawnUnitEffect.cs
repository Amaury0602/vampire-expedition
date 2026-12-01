using Core;
using Units;
using UnityEngine;

namespace Pinball
{
    [CreateAssetMenu(menuName = "Pinball/Effects/Spawn Unit", fileName = "SpawnUnitEffect")]
    public class SpawnUnitEffect : PinballEffect
    {
        public UnitSettings Unit;

        public override void Apply(PinballHit hit)
        {
            if (Unit == null || Unit.Prefab == null)
            {
                Debug.LogWarning($"[SpawnUnitEffect] {name} has no Unit or Unit.Prefab.", this);
                return;
            }

            Game.Level.Deployment.SpawnPlayer(Unit.Prefab);
        }

        public override Sprite GetIcon()
        {
            if (Unit == null)
            {
                return null;
            }

            return Unit.Icon;
        }
    }
}
