using ATMApp.Services;

namespace VotingApp;

internal class Program
{
    static void Main(string[] args)
    {
        var atm = new ATMService();
        atm.Start();
    }
}