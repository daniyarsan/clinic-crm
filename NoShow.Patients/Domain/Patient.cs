using NoShow.SharedKernel;

public class Patient : BaseEntity
{
    private Patient()
    {
    } // EF Core

    public Patient(
        Guid clinicId,
        string name,
        string phone,
        string? email)
    {
        if (clinicId == Guid.Empty)
            throw new ArgumentException("ClinicId is required");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required");

        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone is required");

        Id = Guid.NewGuid();
        ClinicId = clinicId;
        Name = name;
        Phone = phone;
        Email = email;
    }

    public Guid Id { get; private set; }
    public Guid ClinicId { get; private set; }
    public string Name { get; private set; }
    public string Phone { get; private set; }
    public string? Email { get; private set; }
}