namespace ATMApp.Entities;

public class Transaction
{
    public string Username { get; set; }
    public string Type { get; set; } // Deposit, Withdraw, Payment
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }

    public Transaction(string username, string type, decimal amount)
    {
        Username = username;
        Type = type;
        Amount = amount;
        Date = DateTime.Now;
    }

    public override string ToString()
    {
        return $"{Date:G} - {Username} - {Type} - {Amount:C}";
    }
}
