using FastEndpoints;
using MediatR;
using NoShow.Clinics.Application.Queries.ListClinic;

namespace NoShow.Clinics.Endpoints;

internal class ListClinicEndpoints(IMediator mediator) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/clinics");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var response = await mediator.Send(new ListClinicQuery(), ct);

        // Send the real response
        await Send.OkAsync(response, ct);
    }
}