using VotingApp.Entities;

namespace VotingApp.Services;

public class UserService
{
    private readonly List<User> _users = new();

    public User GetOrCreateUser(string username)
    {
        var existing = _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
            return existing;

        var newUser = new User(username);
        _users.Add(newUser);
        return newUser;
    }
}