using dwp_ai.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dwp_ai.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatAgentController(IChatAgentService chatAgentService): ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> ChatToAgent(string message)
    {
        try
        {
            var response = await chatAgentService.ProcessCommand(message);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    } 
}