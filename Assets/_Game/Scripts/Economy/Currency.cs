using Sirenix.OdinInspector;
using UnityEngine;

namespace Economy
{
    [CreateAssetMenu(fileName = "Currency", menuName = "SO/Economy/Currency")]
    public class Currency : ScriptableObject
    {
        [Title("Data")]
        public CurrencyType Type;
        public string DisplayName;
        public Sprite Icon;
    }
}
