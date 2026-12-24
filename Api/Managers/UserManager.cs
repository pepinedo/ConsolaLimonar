using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Managers;

/// <summary>
/// Provides operations for managing users.
/// </summary>
/// <param name="dataContext">The data context used to access user data.</param>
public class UserManager(DataContext dataContext)
{
    /// <summary>
    /// Retrieves a user by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <returns>A task that represents the asynchronous operation and contains the matching user.</returns>
    public async Task<User> GetUserById(int id)
    {
        var user = await dataContext.Users.FirstAsync(u => u.Id == id);
        return user;
    }

    /// <summary>
    /// Retrieves all users.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains all users.</returns>
    public async Task<List<User>> GetAllUsers()
    {
        var users = await dataContext.Users.ToListAsync();
        return users;
    }

    /// <summary>
    /// Creates a user and persists it to the database.
    /// </summary>
    /// <param name="user">The user to create.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the created user.</returns>
    public async Task<User> CreateUser(User user)
    {
        dataContext.Users.Add(user);
        await dataContext.SaveChangesAsync();
        return user;
    }
}
