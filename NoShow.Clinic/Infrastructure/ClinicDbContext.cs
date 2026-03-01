using Microsoft.EntityFrameworkCore;

namespace NoShow.Clinic.Infrastructure;

public class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : DbContext(options)
{
    internal DbSet<Domain.Clinic> Clinics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("clinics");
        
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ClinicDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

}