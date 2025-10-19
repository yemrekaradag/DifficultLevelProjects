using VotingApp.Services;

namespace VotingApp;

internal class Program
{
    static void Main(string[] args)
    {
        var userService = new UserService();
        var votingService = new VotingService(userService);

        Console.WriteLine("🎉 Welcome to the Voting Application!");
        votingService.StartVoting();
    }
}