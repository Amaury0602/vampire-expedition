using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    [CreateAssetMenu(menuName = "TunnelDigger/Digger Settings", fileName = "DiggerSettings")]
    public class DiggerSettings : ScriptableObject
    {
        [Title("Chassis")]
        public float MoveSpeed = 4f;
        public float HopForce = 6f;
        [Title("Arm")]
        public float ArmReach = 2.5f;
        public float ArmSpeed = 6f;
        [Title("Wheel")]
        public float WheelDamage = 3f;
        public float WheelRadius = 0.6f;
        [Title("Fuel")]
        public float FuelCapacity = 20f;
        public float FuelIdleDrain = 1f;
        public float FuelDrillDrain = 1f;

        public float GetBase(DiggerStat stat)
        {
            switch (stat)
            {
                case DiggerStat.MoveSpeed:
                    return MoveSpeed;
                case DiggerStat.HopForce:
                    return HopForce;
                case DiggerStat.ArmReach:
                    return ArmReach;
                case DiggerStat.ArmSpeed:
                    return ArmSpeed;
                case DiggerStat.WheelDamage:
                    return WheelDamage;
                case DiggerStat.WheelRadius:
                    return WheelRadius;
                case DiggerStat.FuelCapacity:
                    return FuelCapacity;
                case DiggerStat.FuelIdleDrain:
                    return FuelIdleDrain;
                case DiggerStat.FuelDrillDrain:
                    return FuelDrillDrain;
                default:
                    return 0f;
            }
        }
    }
}
