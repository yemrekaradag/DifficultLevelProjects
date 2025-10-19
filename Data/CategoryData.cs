using VotingApp.Entities;

namespace VotingApp.Data;

public static class CategoryData
{
    public static List<Category> Categories = new()
    {
        new Category("Best Movie"),
        new Category("Best Tech Stack"),
        new Category("Best Sport")
    };
}
