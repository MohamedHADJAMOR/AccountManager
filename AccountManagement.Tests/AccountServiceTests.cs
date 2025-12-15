public class AccountServiceTests
{
    private readonly AccountService _service;

    public AccountServiceTests()
    {
        var rates = new Dictionary<Currency, decimal>
        {
            { Currency.EUR, 1m },
            { Currency.USD, 1.5m },
            { Currency.JPY, 0.5m }
        };

        var converter = new CurrencyConverter(rates);
        _service = new AccountService(converter);
    }

    [Fact]
    public void Should_Calculate_Balance_At_Given_Date()
    {
        var transactions = new List<Transaction>
        {
            new() { Date = new DateTime(2023, 01, 01), Amount = -100, Currency = Currency.EUR },
            new() { Date = new DateTime(2023, 02, 01), Amount = -200, Currency = Currency.EUR }
        };

        var balance = _service.GetBalanceAtDate(
            new DateTime(2023, 01, 15),
            new DateTime(2023, 02, 28),
            1000m,
            transactions);

        Assert.Equal(800m, balance);
    }

    [Fact]
    public void Should_Return_Top_Categories()
    {
        var transactions = new List<Transaction>
        {
            new() { Amount = -100, Currency = Currency.EUR, Category = "Food" },
            new() { Amount = -300, Currency = Currency.EUR, Category = "Rent" },
            new() { Amount = -50, Currency = Currency.EUR, Category = "Food" }
        };

        var result = _service.GetTopDebitCategories(transactions).ToList();

        Assert.Equal("Rent", result[0].Category);
    }
}