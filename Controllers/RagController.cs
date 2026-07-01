using Microsoft.AspNetCore.Mvc;
using RagDemo.Models;
using RagDemo.Services;

namespace RagDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RagController : ControllerBase
{
    private readonly RagService _ragService;

    public RagController(RagService ragService)
    {
        _ragService = ragService;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] RagRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest("Question cannot be empty.");
        }

        var response = await _ragService.AskAsync(request.Question, request.TopK);

        return Ok(response);
    }
}
