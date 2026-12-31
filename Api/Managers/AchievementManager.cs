using Data;
using Data.DTOs;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Managers;

public class AchievementManager(DataContext dataContext)
{
    public List<Achievement> GetAllAchievements()
    {
        var achievements = dataContext.Achievements.ToList();
        return achievements;
    }

    public async Task UpdateAchievementToUser(UpdateAchievementOnUser dto)
    {
        var user = await dataContext.Users.Include(u => u.Achievements).FirstAsync(u => u.Id == dto.UserId);
        var achievement = await dataContext.Achievements.FirstAsync(a => a.ID == dto.AchievementId);

        if (user == null || achievement == null)
            throw new Exception();

        if (dto.IsAdding)
        {
            var existingAchievement = user.Achievements.FirstOrDefault(a => a.ID == dto.AchievementId);
            if (existingAchievement == null)
                user.Achievements.Add(achievement);
        }
        else
        {
            var existingAchievement = user.Achievements.FirstOrDefault(a => a.ID == dto.AchievementId);
            if (existingAchievement != null)
                user.Achievements.Remove(achievement);
        }

        await dataContext.SaveChangesAsync();
        return;
    }
}
