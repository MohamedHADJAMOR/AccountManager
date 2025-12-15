using System.Globalization;

public static class CsvAccountReader
{
    private static readonly string[] DateFormats = { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" };

    public static AccountData ReadAccountData(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"CSV file not found: {filePath}");

        var lines = File.ReadAllLines(filePath);

        var transactions = ReadTransactions(lines);
        var finalBalance = ReadFinalBalance(lines);
        var rates = ReadRates(lines);

        return new AccountData
        {
            Transactions = transactions,
            FinalBalance = finalBalance,
            Rates = rates
        };
    }

    private static List<Transaction> ReadTransactions(string[] lines)
    {
        var transactions = new List<Transaction>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("Date") || line.StartsWith("Compte au") || line.Contains("/EUR"))
                continue;

            var tParts = line.Split(';');
            if (tParts.Length != 4)
                continue;

            DateTime date;
            if (!TryParseDate(tParts[0], out date))
                continue;

            decimal amount;
            if (!decimal.TryParse(tParts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
                continue;

            if (!Enum.TryParse<Currency>(tParts[2], out var currency))
                continue;

            transactions.Add(new Transaction
            {
                Date = date,
                Amount = amount,
                Currency = currency,
                Category = tParts[3]
            });
        }

        return transactions;
    }

    private static decimal ReadFinalBalance(string[] lines)
    {
        foreach (var line in lines)
        {
            if (line.StartsWith("Compte au"))
            {
                var parts = line.Split(':', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                {
                    var amountStr = new string(parts[1].Where(c => char.IsDigit(c) || c == '.' || c == ',').ToArray());
                    if (decimal.TryParse(amountStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var balance))
                        return balance;
                }
            }
        }
        return 0m;
    }

    private static Dictionary<Currency, decimal> ReadRates(string[] lines)
    {
        var rates = new Dictionary<Currency, decimal>
        {
            { Currency.EUR, 1m }
        };

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || !line.Contains("/EUR"))
                continue;

            var parts = line.Split(new[] { ':', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                var currencyStr = parts[0].Split('/')[0];
                if (Enum.TryParse<Currency>(currencyStr, out var currency) &&
                    decimal.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out var rate))
                {
                    rates[currency] = rate;
                }
            }
        }

        return rates;
    }

    private static bool TryParseDate(string input, out DateTime date)
    {
        foreach (var format in DateFormats)
        {
            if (DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                return true;
        }

        return DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }
}
