using MediatR;

namespace NoShow.Api.Application.EmergencyBooking;

public record CreateEmergencyBookingCommand(
    Guid ClinicId,
    string PatientName,
    string Phone,
    string? Email
) : IRequest<Guid>;