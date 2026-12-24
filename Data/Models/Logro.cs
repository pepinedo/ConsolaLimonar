namespace Data.Models;

public class Achievement
{
    public int ID { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
}
