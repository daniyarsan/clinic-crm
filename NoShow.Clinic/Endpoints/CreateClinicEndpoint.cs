using FastEndpoints;
using MediatR;
using NoShow.Clinic.Application.Commands.CreateClinic;

namespace NoShow.Clinic.Endpoints;

public record AddClinicRequest(string Name, string Timezone);

public sealed class CreateClinicEndpoint(IMediator mediator) : Endpoint<AddClinicRequest, Guid>
{
    public override void Configure()
    {
        Post("/clinics");
        AllowAnonymous(); // or add auth policies
    }

    // Must override!
    public override async Task HandleAsync(AddClinicRequest req, CancellationToken ct)
    {
        var command = new CreateClinicCommand(req.Name, req.Timezone);
        var id = await mediator.Send(command, ct);

        await Send.OkAsync(id, ct); // HTTP 200
        // or use Send.ResponseAsync(id, 201, ct) for Created
    }
}