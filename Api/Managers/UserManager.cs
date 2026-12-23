using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Managers;

/// <summary>
/// Provides operations for managing users.
/// </summary>
/// <param name="_db">The data context used to access user data.</param>
public class UserManager(DataContext _db)
{
    /// <summary>
    /// Retrieves a user by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <returns>A task that represents the asynchronous operation and contains the matching user.</returns>
    public async Task<User> GetUserById(int id)
    {
        var user = await _db.Users.FirstAsync(u => u.Id == id);
        return user;
    }

    /// <summary>
    /// Retrieves all users.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains all users.</returns>
    public async Task<List<User>> GetAllUsers()
    {
        var users = await _db.Users.ToListAsync();
        return users;
    }

    /// <summary>
    /// Creates a user and persists it to the database.
    /// </summary>
    /// <param name="user">The user to create.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the created user.</returns>
    public async Task<User> CreateUser(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
}
