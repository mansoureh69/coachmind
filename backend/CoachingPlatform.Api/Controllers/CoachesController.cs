using CoachingPlatform.Application.Features.Coaches.RegisterCoach;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoachingPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CoachesController(ISender sender) : ControllerBase
{
    /// <summary>Register a new coach (public — called during sign-up).</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterCoachResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCoachCommand command,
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

        return CreatedAtAction(nameof(Register), new { id = result.Value!.CoachId }, result.Value);
    }
}
