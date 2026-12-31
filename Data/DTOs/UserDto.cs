namespace Data.DTOs;

public class UserDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ProfileImageUrl { get; set; } = string.Empty;

    public int BeerCount { get; set; }

    public int VisitCount { get; set; }

    public DateTime CreationDate { get; set; }

    public List<AchievementDto> Achievements { get; set; } = new();
}
