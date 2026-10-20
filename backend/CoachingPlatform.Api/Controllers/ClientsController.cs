using CoachingPlatform.Application.Features.Clients.RegisterClient;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoachingPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ClientsController(ISender sender) : ControllerBase
{
    /// <summary>Register a new client for the current tenant (coach).</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterClientResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterClientCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return UnprocessableEntity(new ProblemDetails
            {
                Title = "Registration Failed",
                Detail = result.Error,
                Status = StatusCodes.Status422UnprocessableEntity
            });

        return CreatedAtAction(nameof(Register), new { id = result.Value!.ClientId }, result.Value);
    }
}
