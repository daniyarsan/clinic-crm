namespace NoShow.Notifications.Domain;

public class Notification
{
    public Guid Id { get; set; }
    public Guid AppointmentId { get; set; }
    public string Channel { get; set; } // SMS / Email / WhatsApp
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
}