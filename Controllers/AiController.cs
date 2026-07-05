using aspnet.Models;
using aspnet.Services;
using Microsoft.AspNetCore.Mvc;
namespace aspnet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly AiService _aiService;
    public AiController(AiService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost]
    [Route("ask")]
    public async Task<IActionResult> Ask([FromBody] AiRequestDto request)
    {
        var prompt = request.prompt ?? string.Empty;
        var AiResult = await _aiService.AskGemini(prompt);
        return Ok(AiResult);
    }
    // if (!ModelState.IsValid) { return BadRequest(ModelState); }
}