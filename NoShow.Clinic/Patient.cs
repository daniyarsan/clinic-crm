public class Patient
{
    public Guid Id { get; private set; }
    public Guid ClinicId { get; private set; }
    public string FullName { get; private set; }

    internal Patient(Guid clinicId, string fullName)
    {
        Id = Guid.NewGuid();
        ClinicId = clinicId;
        FullName = fullName;
    }
}