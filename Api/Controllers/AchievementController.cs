using Api.Managers;
using Data.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AchievementController(AchievementManager achievementManager) : ControllerBase
{
    [HttpGet]
    [Route("[action]")]
    public IActionResult GetAllAchievements()
    {
        try
        {
            var achievements = achievementManager.GetAllAchievements();
            return Ok(achievements);
        }
        catch
        {
            return StatusCode(500, "An error occurred while retrieving achievements.");
        }
    }

    [HttpPut]
    [Route("[action]")]
    public async Task<IActionResult> UpdateAchievementToUser([FromBody] UpdateAchievementOnUser dto)
    {
        try
        {
            await achievementManager.UpdateAchievementToUser(dto);
            return Ok();
        }
        catch
        {
            return StatusCode(500, "An error occurred on UpdateAchievementToUser.");
        }
    }
}
