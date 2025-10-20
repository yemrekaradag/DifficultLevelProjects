using ATMApp.Entities;

namespace ATMApp.Services;

public class EODService
{
    public void WriteReport(List<Transaction> transactions, List<string> fraudLogs)
    {
        string fileName = $"EOD_{DateTime.Now:ddMMyyyy}.txt";
        string filePath = Path.Combine(Environment.CurrentDirectory, fileName);

        using StreamWriter writer = new(filePath);
        writer.WriteLine("===== END OF DAY REPORT =====");
        writer.WriteLine($"Date: {DateTime.Now:G}");
        writer.WriteLine("==============================\n");

        writer.WriteLine("TRANSACTIONS:");
        foreach (var t in transactions)
            writer.WriteLine(t);

        writer.WriteLine("\nFRAUD ATTEMPTS:");
        if (fraudLogs.Count == 0)
            writer.WriteLine("No fraud attempts detected.");
        else
            fraudLogs.ForEach(writer.WriteLine);

        writer.WriteLine("\n==============================");
    }
}
