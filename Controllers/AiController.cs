using System.Security.Claims;
using aspnet.Models;
using aspnet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Infrastructure;
namespace aspnet.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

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

    [HttpGet]
    [Route("summarize")]
    public async Task<IActionResult> Summarize()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var summary = await _aiService.GenerateSummaryAsync(userId);
        return Ok(summary);
    }
}