var accountData = CsvAccountReader.ReadAccountData("account_20230228.csv");
var converter = new CurrencyConverter(accountData.Rates);
var accountService = new AccountService(converter);

var finalDate = new DateTime(2023, 02, 28);
var date = new DateTime(2022, 10, 01);

var balanceAtDate = accountService.GetBalanceAtDate(
    date, finalDate, accountData.FinalBalance, accountData.Transactions);

Console.WriteLine($"Solde au {date:dd/MM/yyyy} : {balanceAtDate:F2} EUR");

Console.WriteLine("\nTop 3 catégories de débit :");
foreach (var cat in accountService.GetTopDebitCategories(accountData.Transactions))
{
    Console.WriteLine($"{cat.Category} : {cat.Total:F2} EUR");
}