namespace Data.DTOs;

public class UpdateAchievementOnUser
{
    public int AchievementId { get; set; }

    public int UserId { get; set; }

    public bool IsAdding { get; set; } = true;
}
