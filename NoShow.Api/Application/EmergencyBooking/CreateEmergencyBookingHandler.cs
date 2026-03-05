using MediatR;
using NoShow.Appointments.Application.Commands.CreateEmergencyAppointment;
using NoShow.Patients.Application.Commands;

namespace NoShow.Api.Application.EmergencyBooking;

public class CreateEmergencyBookingHandler
    : IRequestHandler<CreateEmergencyBookingCommand, Guid>
{
    private readonly IMediator _mediator;

    public CreateEmergencyBookingHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<Guid> Handle(
        CreateEmergencyBookingCommand request,
        CancellationToken ct)
    {
        var patientId = await _mediator.Send(
            new CreateOrGetPatientCommand(
                request.ClinicId,
                request.PatientName,
                request.Phone,
                request.Email),
            ct);

        var appointmentId = await _mediator.Send(
            new CreateEmergencyAppointmentCommand(
                request.ClinicId,
                patientId
            ),
            ct);

        return appointmentId;
    }
}