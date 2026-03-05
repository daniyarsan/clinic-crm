using MediatR;
using Microsoft.EntityFrameworkCore;
using NoShow.Patients.Infrastructure;

namespace NoShow.Patients.Application.Commands.CreateOrGetPatient;

public class CreateOrGetPatientHandler(PatientsDbContext db) : IRequestHandler<CreateOrGetPatientCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateOrGetPatientCommand request,
        CancellationToken ct)
    {
        var existing = await db.Patients
            .FirstOrDefaultAsync(p =>
                    p.ClinicId == request.ClinicId &&
                    p.Phone == request.Phone,
                ct);

        if (existing is not null)
            return existing.Id;

        var patient = new Patient(
            request.ClinicId,
            request.Name,
            request.Phone,
            request.Email);

        db.Patients.Add(patient);
        await db.SaveChangesAsync(ct);

        return patient.Id;
    }
}