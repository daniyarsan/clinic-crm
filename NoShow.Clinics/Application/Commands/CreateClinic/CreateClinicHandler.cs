using MediatR;
using NoShow.Clinics.Infrastructure;
using NoShow.Clinics.Domain;

namespace NoShow.Clinics.Application.Commands.CreateClinic;

public class CreateClinicHandler(ClinicDbContext db) : IRequestHandler<CreateClinicCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateClinicCommand request,
        CancellationToken cancellationToken)
    {
        var clinic = new Clinic(
            request.Name, "UTC");

        db.Clinics.Add(clinic);
        await db.SaveChangesAsync(cancellationToken);

        return clinic.Id;
    }
}