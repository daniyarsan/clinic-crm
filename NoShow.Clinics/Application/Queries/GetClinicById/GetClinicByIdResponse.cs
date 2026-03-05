namespace NoShow.Clinics.Application.Queries.GetClinicById;

public sealed class GetClinicByIdResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string Address { get; init; } = default!;
}