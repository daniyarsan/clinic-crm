using NoShow.SharedKernel;

namespace NoShow.Appointments.Domain.Events;

public class EmergencyAppointmentRequestedEvent : IDomainEvent
{
    public EmergencyAppointmentRequestedEvent(Guid appointmentId)
    {
        AppointmentId = appointmentId;
    }

    public Guid AppointmentId { get; }
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}