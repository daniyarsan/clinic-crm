using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoShow.Appointments.Domain;

namespace NoShow.Appointments.Infrastructure;

public class AppointmentsConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Clinics");

        builder.HasKey(x => x.Id);
    }
}