public class AccountService
{
    private readonly ICurrencyConverter _converter;

    public AccountService(ICurrencyConverter converter)
    {
        _converter = converter;
    }

    public decimal GetBalanceAtDate(
        DateTime targetDate,
        DateTime finalDate,
        decimal finalBalance,
        IEnumerable<Transaction> transactions)
    {
        var afterDate = transactions
            .Where(t => t.Date > targetDate && t.Date <= finalDate);

        var delta = afterDate.Sum(t =>
            _converter.ConvertToEur(Math.Abs(t.Amount), t.Currency)); // J'ai pris la valeur absolue car dans le fichier les montants sont négatifs pour les dépenses. 
                                             // Cela permet de garder la logique de soustraction lors du calcul de la balance.
                                             // À vérifier fonctionnellement : si les montants négatifs représentent déjà la soustraction ou s'il s'agit de gains.
                                             // il serait peut-être plus correct de ne pas utiliser Math.Abs et de sommer directement.
        return finalBalance - delta;
    }

    public IEnumerable<(string Category, decimal Total)> GetTopDebitCategories(
        IEnumerable<Transaction> transactions,
        int top = 3)
    {
        return transactions
            .GroupBy(t => t.Category)
            .Select(g => (
                Category: g.Key,
                Total: g.Sum(t => Math.Abs(
                    _converter.ConvertToEur(t.Amount, t.Currency)))
            ))
            .OrderByDescending(x => x.Total)
            .Take(top);
    }
}