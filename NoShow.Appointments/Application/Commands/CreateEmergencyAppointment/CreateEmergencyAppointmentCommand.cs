using MediatR;

namespace NoShow.Appointments.Application.Commands.CreateEmergencyAppointment;

public record CreateEmergencyAppointmentCommand(
    Guid ClinicId,
    Guid PatientId
) : IRequest<Guid>;