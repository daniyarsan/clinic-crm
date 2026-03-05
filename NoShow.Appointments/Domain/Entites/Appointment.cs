using NoShow.Appointments.Domain.Enums;
using NoShow.Appointments.Domain.Events;
using NoShow.SharedKernel;

namespace NoShow.Appointments.Domain;

public class Appointment : BaseEntity
{
    private Appointment()
    {
    }

    public Guid ClinicId { get; private set; }
    public Guid PatientId { get; private set; }
    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public bool IsEmergency { get; private set; }

    public static Appointment CreateScheduled(
        Guid clinicId,
        Guid patientId,
        DateTime start,
        DateTime end)
    {
        var appointment = new Appointment
        {
            ClinicId = clinicId,
            PatientId = patientId,
            StartAt = start,
            EndAt = end,
            Status = AppointmentStatus.Scheduled,
            IsEmergency = false
        };

        appointment.AddDomainEvent(
            new AppointmentCreatedEvent(appointment.Id));

        return appointment;
    }

    public static Appointment CreateEmergencyRequest(
        Guid clinicId,
        Guid patientId)
    {
        var appointment = new Appointment
        {
            ClinicId = clinicId,
            PatientId = patientId,
            Status = AppointmentStatus.PendingApproval,
            IsEmergency = true
        };

        appointment.AddDomainEvent(
            new EmergencyAppointmentRequestedEvent(appointment.Id));

        return appointment;
    }

    public void Approve(DateTime start, DateTime end)
    {
        if (Status != AppointmentStatus.PendingApproval)
            throw new InvalidOperationException("Not pending approval");

        StartAt = start;
        EndAt = end;
        Status = AppointmentStatus.Scheduled;

        AddDomainEvent(new AppointmentApprovedEvent(Id));
    }

    public void MarkNoShow()
    {
        Status = AppointmentStatus.NoShow;
    }
}