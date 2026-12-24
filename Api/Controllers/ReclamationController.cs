using Api.Managers;
using Data.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReclamationController(ReclamationManager reclamationManager) : ControllerBase
{
    [HttpGet]
    [Route("[action]")]
    public IActionResult GetAllReclamations()
    {
        try
        {
            var reclamations = reclamationManager.GetAllReclamations();
            return Ok(reclamations);
        }
        catch
        {
            return StatusCode(500, "An error occurred while retrieving reclamations.");
        }
    }

    [HttpPost]
    [Route("[action]")]
    public IActionResult CreateReclamation([FromBody] Reclamation reclamation)
    {
        try
        {
            var createdReclamation = reclamationManager.CreateReclamation(reclamation);
            return CreatedAtAction(nameof(GetAllReclamations), new { id = createdReclamation.ID }, createdReclamation);
        }
        catch
        {
            return StatusCode(500, "An error occurred while creating the reclamation.");
        }
    }
}
