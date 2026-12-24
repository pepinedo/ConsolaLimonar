using Data;
using Data.Models;

namespace Api.Managers;

public class AchievementManager(DataContext dataContext)
{
    public List<Achievement> GetAllAchievements()
    {
        var achievements = dataContext.Achievements.ToList();
        return achievements;
    }
}
