namespace NoShow.Clinics.Application.Queries.ListClinic;

public sealed class ListClinicResponse
{
    public required List<ClinicItem> Clinics { get; init; }
}