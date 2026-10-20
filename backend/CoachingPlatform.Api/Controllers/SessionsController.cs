using CoachingPlatform.Application.Features.Sessions.BookSession;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoachingPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class SessionsController(ISender sender) : ControllerBase
{
    /// <summary>Book a coaching session for a client.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookSessionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Book(
        [FromBody] BookSessionCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return UnprocessableEntity(new ProblemDetails
            {
                Title = "Booking Failed",
                Detail = result.Error,
                Status = StatusCodes.Status422UnprocessableEntity
            });

        return CreatedAtAction(nameof(Book), new { id = result.Value!.SessionId }, result.Value);
    }
}
