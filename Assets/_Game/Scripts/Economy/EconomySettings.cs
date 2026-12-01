using System.Collections.Generic;
using UnityEngine;

namespace Economy
{
    [CreateAssetMenu(fileName = "EconomySettings", menuName = "SO/Economy/EconomySettings")]
    public class EconomySettings : ScriptableObject
    {
        public CurrencySave Save;
        public List<Currency> Currencies = new();
    }
}
