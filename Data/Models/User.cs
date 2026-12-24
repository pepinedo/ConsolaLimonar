namespace Data.Models;

/// <summary>
/// Represents a user and their associated profile information.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string Color { get; set; } = "#FFFFFF"; // Default color is white

    public int BeerCount { get; set; } = 0;

    public ICollection<Achievement> Achievements { get; set; } = new List<Achievement>();
}
