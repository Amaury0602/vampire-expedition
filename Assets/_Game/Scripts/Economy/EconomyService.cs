using System.Collections.Generic;

namespace Economy
{
    public class EconomyService
    {
        public const string PlayerAccountId = "Player";

        private readonly CurrencySave _save;
        private readonly List<Currency> _currencies = new();

        public IReadOnlyList<Currency> Currencies
        {
            get
            {
                return _currencies;
            }
        }

        public Account PlayerAccount
        {
            get
            {
                return Get(PlayerAccountId);
            }
        }

        public EconomySettings Settings { get; }

        public EconomyService(EconomySettings settings)
        {
            Settings = settings;
            _save = settings.Save;

            for (int i = 0; i < settings.Currencies.Count; i++)
            {
                if (settings.Currencies[i] != null)
                {
                    _currencies.Add(settings.Currencies[i]);
                }
            }

            _save.Load();
        }

        public Currency GetCurrency(CurrencyType type)
        {
            for (int i = 0; i < _currencies.Count; i++)
            {
                if (_currencies[i].Type == type)
                {
                    return _currencies[i];
                }
            }

            return null;
        }

        public Account Get(string id)
        {
            List<Account> accounts = _save.Accounts;
            for (int i = 0; i < accounts.Count; i++)
            {
                if (accounts[i].Id == id)
                {
                    return accounts[i];
                }
            }

            Account account = new Account(id);
            accounts.Add(account);
            return account;
        }

        public void Flush()
        {
            _save.Save();
        }
    }
}
