using Api.Managers;
using Data.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(UserManager _userManager) : ControllerBase
{
    /// <summary>
    /// Gets a user by identifier.
    /// </summary>
    /// <param name="id">The user identifier.</param>
    /// <returns>An <see cref="OkObjectResult"/> containing the user when found, or a <see cref="NotFoundResult"/> when the user
    /// cannot be found.</returns>
    [HttpGet]
    [Route("[action]/{id}")]
    public async Task<IActionResult> GetUser([FromRoute] int id)
    {
        try
        {
            var user = await _userManager.GetUserById(id);
            return Ok(user);
        }
        catch (Exception)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Retrieves all users asynchronously.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> containing the retrieved users.</returns>
    [HttpGet]
    [Route("[action]")]
    public async Task<IActionResult> GetAllUsers()
    {
        try
        {
            var users = await _userManager.GetAllUsers();
            return Ok(users);
        }
        catch
        {
            return StatusCode(500, "An error occurred while retrieving users.");
        }

    }

    [HttpPost]
    [Route("[action]")]
    public async Task<IActionResult> CreateUser([FromBody] User user)
    {
        try
        {
            var createdUser = await _userManager.CreateUser(user);
            return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    [Route("[action]")]
    public async Task<IActionResult> UpdateUser([FromBody] User user)
    {
        try
        {
            var updatedUser = await _userManager.UpdateUser(user);
            return Ok(updatedUser);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
