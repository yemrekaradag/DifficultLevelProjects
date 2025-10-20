using ATMApp.Entities;
using ATMApp.Data;

namespace ATMApp.Services;

public class ATMService
{
    private readonly List<Transaction> _transactions = new();
    private readonly List<string> _fraudLogs = new();
    private User? _currentUser;

    public void Start()
    {
        Console.WriteLine("💳 Welcome to the ATM Application!");

        while (true)
        {
            if (_currentUser == null)
            {
                Console.Write("\nEnter username: ");
                string username = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Enter password: ");
                string password = Console.ReadLine()?.Trim() ?? "";

                var user = UserData.Users.FirstOrDefault(u =>
                    u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                    u.Password == password);

                if (user == null)
                {
                    Console.WriteLine("❌ Invalid username or password!");
                    _fraudLogs.Add($"{DateTime.Now:G} - Failed login attempt by '{username}'");
                    continue;
                }

                _currentUser = user;
                Console.WriteLine($"\n✅ Welcome, {_currentUser.Username}!");
            }

            Console.WriteLine("\nSelect an operation:");
            Console.WriteLine("1. Withdraw Money");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Make a Payment");
            Console.WriteLine("4. Check Balance");
            Console.WriteLine("5. End of Day Report");
            Console.WriteLine("6. Logout");

            Console.Write("\nEnter choice: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": Withdraw(); break;
                case "2": Deposit(); break;
                case "3": Payment(); break;
                case "4": ShowBalance(); break;
                case "5": EndOfDay(); break;
                case "6": Logout(); break;
                default:
                    Console.WriteLine("⚠ Invalid choice. Try again.");
                    break;
            }
        }
    }

    private void Withdraw()
    {
        Console.Write("Enter amount to withdraw: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            if (_currentUser!.Balance >= amount)
            {
                _currentUser.Balance -= amount;
                _transactions.Add(new Transaction(_currentUser.Username, "Withdraw", amount));
                Console.WriteLine($"💰 You withdrew {amount:C}. New balance: {_currentUser.Balance:C}");
            }
            else
                Console.WriteLine("❌ Insufficient funds.");
        }
        else
            Console.WriteLine("⚠ Invalid amount.");
    }

    private void Deposit()
    {
        Console.Write("Enter amount to deposit: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            _currentUser!.Balance += amount;
            _transactions.Add(new Transaction(_currentUser.Username, "Deposit", amount));
            Console.WriteLine($"✅ {amount:C} deposited. New balance: {_currentUser.Balance:C}");
        }
        else
            Console.WriteLine("⚠ Invalid amount.");
    }

    private void Payment()
    {
        Console.Write("Enter payment amount: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            if (_currentUser!.Balance >= amount)
            {
                _currentUser.Balance -= amount;
                _transactions.Add(new Transaction(_currentUser.Username, "Payment", amount));
                Console.WriteLine($"✅ Payment of {amount:C} made successfully!");
            }
            else
                Console.WriteLine("❌ Insufficient funds.");
        }
        else
            Console.WriteLine("⚠ Invalid amount.");
    }

    private void ShowBalance()
    {
        Console.WriteLine($"💵 Your current balance: {_currentUser!.Balance:C}");
    }

    private void Logout()
    {
        Console.WriteLine($"\n👋 Goodbye, {_currentUser!.Username}!");
        _currentUser = null;
    }

    private void EndOfDay()
    {
        var eodService = new EODService();
        eodService.WriteReport(_transactions, _fraudLogs);
        Console.WriteLine("\n📄 End of Day report has been saved successfully!");
    }
}
