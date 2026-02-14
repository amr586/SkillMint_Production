
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMint.Application.Services;

namespace SkillMint.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgentController : ControllerBase
{
    private readonly AiAgentService _agent;

    public AgentController(AiAgentService agent)
    {
        _agent = agent;
    }

    [Authorize]
    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] SkillRequest request)
    {
        var result = await _agent.GenerateBusinessAsync(request.Skill);
        return Ok(result);
    }
}

public class SkillRequest
{
    public string Skill { get; set; }
}
