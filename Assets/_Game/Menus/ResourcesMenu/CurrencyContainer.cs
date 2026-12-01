using Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menus
{
    public class CurrencyContainer : MonoBehaviour
    {
        [SerializeField] private TMP_Text _currencyText;
        [SerializeField] private Image _icon;

        public Currency Currency { get; private set; }

        public void Setup(Currency currency, float amount)
        {
            Currency = currency;

            if (_icon != null)
            {
                _icon.sprite = currency.Icon;
                _icon.enabled = currency.Icon != null;
            }

            SetAmount(amount);
        }

        public void SetAmount(float amount)
        {
            if (_currencyText != null)
            {
                _currencyText.text = Mathf.FloorToInt(amount).ToString();
            }
        }
    }
}
