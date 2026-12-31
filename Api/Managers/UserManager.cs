using Data;
using Data.DTOs;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Managers;

/// <summary>
/// Provides operations for managing users.
/// </summary>
/// <param name="_dataContext">The data context used to access user data.</param>
public class UserManager(DataContext _dataContext)
{
    /// <summary>
    /// Retrieves a user by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <returns>A task that represents the asynchronous operation and contains the matching user.</returns>
    public async Task<UserDto> GetUserById(int id)
    {
        var user = await _dataContext.Users
            .Include(u => u.Achievements)
            .FirstAsync(u => u.Id == id);
        return ToUserDto(user);
    }

    /// <summary>
    /// Retrieves all users.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains all users.</returns>
    public async Task<List<UserDto>> GetAllUsers()
    {
        var users = await _dataContext.Users
            .Include(u => u.Achievements)
            .ToListAsync();
        return users.Select(ToUserDto).ToList();
    }

    /// <summary>
    /// Creates a user and persists it to the database.
    /// </summary>
    /// <param name="userDto">The user data to create.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the created user.</returns>
    public async Task<UserDto> CreateUser(UserDto userDto)
    {
        var user = new User
        {
            Name = userDto.Name,
            Description = userDto.Description,
            ProfileImageUrl = userDto.ProfileImageUrl,
            BeerCount = userDto.BeerCount,
            VisitCount = userDto.VisitCount,
            CreationDate = userDto.CreationDate
        };

        _dataContext.Users.Add(user);
        await _dataContext.SaveChangesAsync();

        return ToUserDto(user);
    }

    /// <summary>
    /// Updates an existing user's name and beer count.
    /// </summary>
    /// <param name="userDto">The user data containing the identifier and updated values.</param>
    /// <returns>The updated user.</returns>
    /// <exception cref="Exception">Thrown when no user exists with the specified identifier.</exception>
    public async Task<UserDto> UpdateUser(UserDto userDto)
    {
        var existingUser = await _dataContext.Users
            .Include(u => u.Achievements)
            .FirstOrDefaultAsync(u => u.Id == userDto.Id);
        if (existingUser == null)
            throw new Exception("User not found");

        existingUser.Name = userDto.Name;
        existingUser.BeerCount = userDto.BeerCount;

        await _dataContext.SaveChangesAsync();
        return ToUserDto(existingUser);
    }

    private static UserDto ToUserDto(User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Description = user.Description,
        ProfileImageUrl = user.ProfileImageUrl,
        BeerCount = user.BeerCount,
        VisitCount = user.VisitCount,
        CreationDate = user.CreationDate,
        Achievements = user.Achievements.Select(achievement => new AchievementDto
        {
            ID = achievement.ID,
            Title = achievement.Title,
            Description = achievement.Description,
            IsSecret = achievement.IsSecret,
            IsUnique = achievement.IsUnique,
            Range = achievement.Range,
            Icon = achievement.Icon
        }).ToList()
    };
}
