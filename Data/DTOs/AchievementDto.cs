namespace Data.DTOs;

public class AchievementDto
{
    public int ID { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsSecret { get; set; }

    public bool IsUnique { get; set; }

    public int? Range { get; set; }

    public string Icon { get; set; } = string.Empty;
}
