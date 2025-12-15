public class CurrencyConverter : ICurrencyConverter
{
    private readonly Dictionary<Currency, decimal> _rates;

    public CurrencyConverter(Dictionary<Currency, decimal> rates)
    {
        _rates = rates;
    }

    public decimal ConvertToEur(decimal amount, Currency currency)
        => amount * _rates[currency];
}
