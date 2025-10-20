using ATMApp.Entities;

namespace ATMApp.Data;

public static class UserData
{
    public static List<User> Users = new()
    {
        new User("yunus", "1234", 5000),
        new User("emre", "4321", 3500),
        new User("admin", "0000", 10000)
    };
}
