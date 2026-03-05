using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoShow.Api.Application.EmergencyBooking;

namespace NoShow.Api.Controllers;

[ApiController]
[Route("appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("emergency")]
    public async Task<IActionResult> CreateEmergency(
        CreateEmergencyBookingCommand command,
        CancellationToken ct)
    {
        var id = await _mediator.Send(command, ct);
        return Ok(id);
    }
}