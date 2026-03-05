using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using NoShow.Clinics.Application.Queries.GetClinicById;

namespace NoShow.Clinics.Endpoints;

public sealed class GetClinicByIdRequest
{
    [BindFrom("id")] public Guid Id { get; init; }
}

internal class GetClinicByIdEndpoint(IMediator mediator) : Endpoint<GetClinicByIdRequest, GetClinicByIdResponse>
{
    public override void Configure()
    {
        Get("/clinics/{id:guid}");
        AllowAnonymous();

        Description(d => d
            .Produces<GetClinicByIdResponse>()
            .Produces(404));
    }

    public override async Task HandleAsync(GetClinicByIdRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetClinicByIdQuery(req.Id), ct);

        if (result is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(result, ct);
    }
}