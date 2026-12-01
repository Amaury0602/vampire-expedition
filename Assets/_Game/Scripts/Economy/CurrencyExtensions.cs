using Core;

namespace Economy
{
    public static class CurrencyExtensions
    {
        public static Currency ToCurrency(this CurrencyType type)
        {
            if (Game.Economy == null)
            {
                return null;
            }

            return Game.Economy.GetCurrency(type);
        }
    }
}
