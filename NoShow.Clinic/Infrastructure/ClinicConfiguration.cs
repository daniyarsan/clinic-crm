using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NoShow.Clinic.Infrastructure;

public class ClinicConfiguration : IEntityTypeConfiguration<Domain.Clinic>
{
    public void Configure(EntityTypeBuilder<Domain.Clinic> builder)
    {
        builder.ToTable("Clinics");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Timezone)
            .IsRequired()
            .HasMaxLength(100);

    }
}