using Data;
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
    public async Task<User> GetUserById(int id)
    {
        var user = await _dataContext.Users.FirstAsync(u => u.Id == id);
        return user;
    }

    /// <summary>
    /// Retrieves all users.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains all users.</returns>
    public async Task<List<User>> GetAllUsers()
    {
        var users = await _dataContext.Users.ToListAsync();
        return users;
    }

    /// <summary>
    /// Creates a user and persists it to the database.
    /// </summary>
    /// <param name="user">The user to create.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the created user.</returns>
    public async Task<User> CreateUser(User user)
    {
        _dataContext.Users.Add(user);
        await _dataContext.SaveChangesAsync();

        var createdUser = await _dataContext.Users.FirstAsync(u => u.Id == user.Id);
        return createdUser;
    }

    /// <summary>
    /// Updates an existing user's name, color, and beer count.
    /// </summary>
    /// <param name="user">The user containing the identifier and updated values.</param>
    /// <returns>The updated user.</returns>
    /// <exception cref="Exception">Thrown when no user exists with the specified identifier.</exception>
    public async Task<User> UpdateUser(User user)
    {
        var existingUser = _dataContext.Users.FirstOrDefault(u => u.Id == user.Id);
        if (existingUser == null)
            throw new Exception("User not found");

        existingUser.Name = user.Name;
        existingUser.BeerCount = user.BeerCount;

        await _dataContext.SaveChangesAsync();
        return existingUser;
    }
}
