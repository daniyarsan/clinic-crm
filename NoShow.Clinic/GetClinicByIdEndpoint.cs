using FastEndpoints;

namespace NoShow.Clinic;

internal class GetClinicByIdEndpoint(IClinicService clinicService): Endpoint<GetClinicByIdRequest, ClinicDto>
{
    public override void Configure()
    {
        Get("/clinics/{Id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetClinicByIdRequest req, CancellationToken ct)
    {
        var clinic = await clinicService.GetClinicByIdAsync(req.Id);
        if (clinic is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.ResponseAsync(clinic, cancellation: ct);
    }
}