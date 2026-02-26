using FastEndpoints;

namespace NoShow.Clinic;

public class GetClinicByIdRequest()
{
    public Guid Id { get; set; }
}

internal class ListClinicEndpoints(IClinicService clinicService) : EndpointWithoutRequest<ListClinicResponse>
{

    public override void Configure()
    {
        Get("/clinics");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var response = new ListClinicResponse
        {
            Clinics = await clinicService.ListClinicsAsync()
        };
        
        await Send.OkAsync(response, cancellation: ct);
    }

}