using NoShow.Clinic;

internal interface IClinicService
{
    Task<List<ClinicDto>> ListClinicsAsync();
    Task<ClinicDto> GetClinicByIdAsync(Guid id);
    Task CreateClinicAsync(ClinicDto newClinic);
    Task DeleteClinicAsync(Guid id);
}