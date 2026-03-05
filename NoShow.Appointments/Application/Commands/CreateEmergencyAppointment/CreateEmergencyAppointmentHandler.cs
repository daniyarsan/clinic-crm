using MediatR;
using NoShow.Appointments.Domain;
using NoShow.Appointments.Infrastructure;

namespace NoShow.Appointments.Application.Commands.CreateEmergencyAppointment;

public class CreateEmergencyAppointmentHandler(AppointmentsDbContext db)
    : IRequestHandler<CreateEmergencyAppointmentCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateEmergencyAppointmentCommand request,
        CancellationToken ct)
    {
        var appointment =
            Appointment.CreateEmergencyRequest(
                request.ClinicId,
                request.PatientId);

        db.Appointments.Add(appointment);
        await db.SaveChangesAsync(ct);

        return appointment.Id;
    }
}