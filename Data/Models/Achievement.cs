using System.Diagnostics.Contracts;

namespace Data.Models;

public class Achievement
{
    public int ID { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsSecret { get; set; } = false;

    public bool IsUnique { get; set; } = false;

    public int? Range { get; set; }

    public string Icon { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
}
