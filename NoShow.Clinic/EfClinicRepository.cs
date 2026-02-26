using Microsoft.EntityFrameworkCore;
using NoShow.Clinic.Domain;


internal class EfClinicRepository : IClinicRepository 
{
    private readonly ClinicDbContext _dbContext;
    
    public EfClinicRepository(ClinicDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Clinic clinic)
    {
        _dbContext.Add(clinic);
        return Task.CompletedTask;
    }
    
    public async Task<Clinic?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Clinics.FindAsync(id);
    }

    public async Task<List<Clinic>> ListAsync()
    {
        return await _dbContext.Clinics.ToListAsync();
    }

    public Task DeleteAsync(Clinic clinic)
    {
        _dbContext.Remove(clinic);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}