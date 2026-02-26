using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoShow.Clinic.Domain;

public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        builder.ToTable("Clinics");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Timezone)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasData(GetSampleClinicData());
    }

    private static IEnumerable<Clinic> GetSampleClinicData()
    {
        return new List<Clinic>
        {
            new Clinic(
                new Guid("11111111-1111-1111-1111-111111111111"),
                "Clinic 1",
                "UTC"
            ),
            new Clinic(
                new Guid("22222222-2222-2222-2222-222222222222"),
                "Clinic 2",
                "UTC"
            ),
            new Clinic(
                new Guid("33333333-3333-3333-3333-333333333333"),
                "Clinic 3",
                "UTC"
            )
        };
    }
}