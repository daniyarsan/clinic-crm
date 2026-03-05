using MediatR;
using NoShow.Appointments.Domain;
using NoShow.Appointments.Infrastructure;

namespace NoShow.Appointments.Application.Commands.CreateAppointment;

public class CreateAppointmentHandler(AppointmentsDbContext db) : IRequestHandler<CreateAppointmentCommand, Guid>
{
    public async Task<Guid> Handle(CreateAppointmentCommand request, CancellationToken ct)
    {
        var appointment = Appointment.CreateScheduled(
            request.ClinicId,
            request.PatientId,
            request.StartAt,
            request.EndAt
        );

        db.Appointments.Add(appointment);

        await db.SaveChangesAsync(ct);

        return appointment.Id;
    }
}