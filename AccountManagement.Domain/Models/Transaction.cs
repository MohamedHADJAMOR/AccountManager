public class Transaction {
   public DateTime Date { get; set; }
   public decimal Amount { get; set; }
   public Currency Currency { get; set; }
    public string Category { get; set; } = string.Empty;
}