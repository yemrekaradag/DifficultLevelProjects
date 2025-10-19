using VotingApp.Entities;
using VotingApp.Data;

namespace VotingApp.Services;

public class VotingService
{
    private readonly UserService _userService;

    public VotingService(UserService userService)
    {
        _userService = userService;
    }

    public void StartVoting()
    {
        while (true)
        {
            Console.WriteLine("\nEnter your username:");
            var username = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(username)) continue;

            var user = _userService.GetOrCreateUser(username);

            Console.WriteLine("\nAvailable Categories:");
            for (int i = 0; i < CategoryData.Categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {CategoryData.Categories[i].Name}");
            }

            Console.WriteLine("\nSelect a category by number:");
            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > CategoryData.Categories.Count)
            {
                Console.WriteLine("Invalid selection. Try again.\n");
                continue;
            }

            var selectedCategory = CategoryData.Categories[choice - 1];

            if (user.VotedCategory == selectedCategory.Name)
            {
                Console.WriteLine($"\n⚠ You already voted for '{selectedCategory.Name}'.");
                continue;
            }

            if (!string.IsNullOrEmpty(user.VotedCategory))
            {
                var previous = CategoryData.Categories.FirstOrDefault(c => c.Name == user.VotedCategory);
                if (previous != null)
                {
                    previous.VoteCount--;
                    Console.WriteLine($"\n🗑 Your previous vote for '{previous.Name}' was removed.");
                }
            }

            selectedCategory.VoteCount++;
            user.VotedCategory = selectedCategory.Name;

            Console.WriteLine($"\n✅ {user.Username} voted for '{selectedCategory.Name}'!");

            ShowResults();
        }
    }

    private void ShowResults()
    {
        Console.WriteLine("\n📊 Current Voting Results:");
        int totalVotes = CategoryData.Categories.Sum(c => c.VoteCount);
        foreach (var category in CategoryData.Categories)
        {
            double percent = totalVotes > 0 ? (category.VoteCount / (double)totalVotes) * 100 : 0;
            Console.WriteLine($"{category.Name}: {category.VoteCount} votes ({percent:F1}%)");
        }
        Console.WriteLine();
    }
}