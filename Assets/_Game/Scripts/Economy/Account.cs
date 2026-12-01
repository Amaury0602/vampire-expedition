using System;
using System.Collections.Generic;

namespace Economy
{
    [Serializable]
    public class CurrencyAmount
    {
        public CurrencyType Type;
        public float Amount;
    }

    [Serializable]
    public class Account
    {
        public string Id;
        public List<CurrencyAmount> Balances = new();

        public event Action Updated;

        public Account()
        {
        }

        public Account(string id)
        {
            Id = id;
        }

        public void Add(CurrencyType type, float amount)
        {
            if (amount == 0f)
            {
                return;
            }

            CurrencyAmount balance = GetOrCreate(type);
            balance.Amount += amount;
            Updated?.Invoke();
        }

        public bool TrySpend(CurrencyType type, float amount)
        {
            CurrencyAmount balance = Find(type);
            if (balance == null || balance.Amount < amount)
            {
                return false;
            }

            balance.Amount -= amount;
            Updated?.Invoke();
            return true;
        }

        public bool TrySpend(Price price)
        {
            if (price.Amount <= 0f)
            {
                return true;
            }

            if (price.Currency == null)
            {
                return false;
            }

            return TrySpend(price.Currency.Type, price.Amount);
        }

        public bool CanBuy(Price price)
        {
            if (price.Amount <= 0f)
            {
                return true;
            }

            if (price.Currency == null)
            {
                return false;
            }

            return GetAmount(price.Currency.Type) >= price.Amount;
        }

        public float GetAmount(CurrencyType type)
        {
            CurrencyAmount balance = Find(type);
            if (balance == null)
            {
                return 0f;
            }

            return balance.Amount;
        }

        private CurrencyAmount Find(CurrencyType type)
        {
            for (int i = 0; i < Balances.Count; i++)
            {
                if (Balances[i].Type == type)
                {
                    return Balances[i];
                }
            }

            return null;
        }

        private CurrencyAmount GetOrCreate(CurrencyType type)
        {
            CurrencyAmount balance = Find(type);
            if (balance != null)
            {
                return balance;
            }

            balance = new CurrencyAmount { Type = type };
            Balances.Add(balance);
            return balance;
        }
    }
}
