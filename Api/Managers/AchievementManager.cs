using Data;
using Data.DTOs;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Managers;

public class AchievementManager(DataContext dataContext)
{
    public List<AchievementDto> GetAllAchievements()
    {
        return dataContext.Achievements
            .Select(achievement => new AchievementDto
            {
                ID = achievement.ID,
                Title = achievement.Title,
                Description = achievement.Description,
                IsSecret = achievement.IsSecret,
                IsUnique = achievement.IsUnique,
                Range = achievement.Range,
                Icon = achievement.Icon
            })
            .ToList();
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
