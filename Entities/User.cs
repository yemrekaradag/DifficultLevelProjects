namespace VotingApp.Entities;

public class User
{
    public string Username { get; set; }
    public string? VotedCategory { get; set; }

    public User(string username)
    {
        Username = username;
    }
}