using UnityEngine;

namespace Units
{
    [CreateAssetMenu(menuName = "Units/Unit", fileName = "Unit")]
    public class UnitSettings : ScriptableObject
    {
        public string Name;
        public Sprite Icon;
        public UnitController Prefab;
    }
}
