using NoShow.SharedKernel;

namespace NoShow.Appointments.Domain.Events;

public class AppointmentApprovedEvent(Guid appointmentId) : IDomainEvent
{
    public Guid AppointmentId { get; } = appointmentId;
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}