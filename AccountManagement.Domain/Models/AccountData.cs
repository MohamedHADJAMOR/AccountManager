public class AccountData {
   public IEnumerable<Transaction> Transactions { get; set; }
   public decimal FinalBalance { get; set; }
    public Dictionary<Currency, decimal> Rates { get; set; } = new();

}