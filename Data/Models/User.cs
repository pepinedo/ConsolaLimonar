using System.Runtime.CompilerServices;

namespace Data.Models;

/// <summary>
/// Represents a user and their associated profile information.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ProfileImageUrl { get; set; } = string.Empty;

    public int BeerCount { get; set; } = 0;

    public int VisitCount { get; set; } = 1;

    public DateTime CreationDate { get; set; } = DateTime.Now;

    public ICollection<Achievement> Achievements { get; set; } = new List<Achievement>();
}
