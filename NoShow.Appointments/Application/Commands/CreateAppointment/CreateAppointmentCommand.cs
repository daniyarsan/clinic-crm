using MediatR;

namespace NoShow.Appointments.Application.Commands.CreateAppointment;

public record CreateAppointmentCommand(
    Guid ClinicId,
    Guid PatientId,
    DateTime StartAt,
    DateTime EndAt
) : IRequest<Guid>;