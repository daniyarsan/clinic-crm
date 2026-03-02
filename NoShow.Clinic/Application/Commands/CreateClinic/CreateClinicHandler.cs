using MediatR;
using NoShow.Clinic.Infrastructure;

namespace NoShow.Clinic.Application.Commands.CreateClinic;

public class CreateClinicHandler(ClinicDbContext db) : IRequestHandler<CreateClinicCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateClinicCommand request,
        CancellationToken cancellationToken)
    {
        var clinic = new Domain.Clinic(
            request.Name, "UTC");

        db.Clinics.Add(clinic);
        await db.SaveChangesAsync(cancellationToken);

        return clinic.Id;
    }
}