using FastEndpoints;
using MediatR;
using NoShow.Clinic.Application.CreateClinic;

namespace NoShow.Clinic.Endpoints;

public sealed class CreateClinicEndpoint(IMediator mediator) : Endpoint<CreateClinicCommand, Guid>
{
    public override void Configure()
    {
        Post("/clinics");
        AllowAnonymous(); 
    }

    public override async Task HandleAsync(
        CreateClinicCommand req,
        CancellationToken ct)
    {
        var id = await mediator.Send(req, ct);

        await Send.ResponseAsync(id, 201, ct);
    }
}