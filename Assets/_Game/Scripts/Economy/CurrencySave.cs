using SaveSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Economy
{
    [CreateAssetMenu(fileName = "CurrencySave", menuName = "SO/Save/CurrencySave")]
    public class CurrencySave : SaveBase
    {
        public List<Account> Accounts = new();

        protected override void OnReset()
        {
            Accounts.Clear();
        }
    }
}
