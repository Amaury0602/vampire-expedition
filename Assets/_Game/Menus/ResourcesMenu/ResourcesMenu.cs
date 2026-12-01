using System.Collections.Generic;
using Core;
using Economy;
using Pooling;
using UnityEngine;

namespace Menus
{
    public class ResourcesMenu : Menu
    {
        [SerializeField] private CurrencyContainer _containerPrefab;
        [SerializeField] private Transform _layout;

        private readonly List<CurrencyContainer> _containers = new();
        private Account _account;

        public override void Show()
        {
            base.Show();

            Clear();

            if (Game.Economy == null)
            {
                Debug.LogError("[ResourcesMenu] Show : Game.Economy not initialized.");
                return;
            }

            _account = Game.Economy.PlayerAccount;
            _account.Updated += OnAccountUpdated;

            IReadOnlyList<Currency> currencies = Game.Economy.Currencies;
            for (int i = 0; i < currencies.Count; i++)
            {
                Currency currency = currencies[i];
                CurrencyContainer container = _containerPrefab.Get();
                Transform containerTransform = container.transform;
                containerTransform.SetParent(_layout, false);
                containerTransform.localScale = Vector3.one;
                containerTransform.SetAsLastSibling();
                container.Setup(currency, _account.GetAmount(currency.Type));
                _containers.Add(container);
            }
        }

        public override void Hide()
        {
            Clear();
            base.Hide();
        }

        private void OnDestroy()
        {
            Clear();
        }

        private void Clear()
        {
            if (_account != null)
            {
                _account.Updated -= OnAccountUpdated;
                _account = null;
            }

            for (int i = 0; i < _containers.Count; i++)
            {
                if (_containers[i] != null)
                {
                    _containers[i].Release();
                }
            }

            _containers.Clear();
        }

        private void OnAccountUpdated()
        {
            for (int i = 0; i < _containers.Count; i++)
            {
                CurrencyContainer container = _containers[i];
                container.SetAmount(_account.GetAmount(container.Currency.Type));
            }
        }
    }
}
