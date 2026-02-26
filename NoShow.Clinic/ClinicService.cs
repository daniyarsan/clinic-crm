using NoShow.Clinic.Domain;

namespace NoShow.Clinic;

internal class ClinicService(IClinicRepository clinicRepository) : IClinicService
{
    
    private readonly IClinicRepository _clinicRepository = clinicRepository;

    public async Task<List<ClinicDto>> ListClinicsAsync()
    {
        return (await _clinicRepository.ListAsync())
            .Select(clinic => new ClinicDto(clinic.Id, clinic.Name)).ToList();
    }

    public async Task CreateClinicAsync(ClinicDto newClinic)
    {
        var clinic = new Domain.Clinic(newClinic.Id, newClinic.Name, "UTC");
        
        await _clinicRepository.AddAsync(clinic);
        await _clinicRepository.SaveChangesAsync();
        
    }
    
    public async Task<ClinicDto> GetClinicByIdAsync(Guid id)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id);
        return new ClinicDto(clinic!.Id, clinic.Name);
    }

    public async Task DeleteClinicAsync(Guid id)
    {
        var bookToDelete = await _clinicRepository.GetByIdAsync(id);
        if (bookToDelete is not null)
        {
            await _clinicRepository.DeleteAsync(bookToDelete);
            await _clinicRepository.SaveChangesAsync();
        }

    }
}