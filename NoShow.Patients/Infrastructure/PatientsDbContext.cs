using Microsoft.EntityFrameworkCore;

namespace NoShow.Patients.Infrastructure;

public class PatientsDbContext(DbContextOptions<PatientsDbContext> options) : DbContext(options)
{
    internal DbSet<Patient> Patients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("patients");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PatientsDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}