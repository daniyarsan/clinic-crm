namespace NoShow.Clinic.Domain;

internal interface IClinicRepository : IReadOnlyClinicRepository
{
    Task AddAsync(Clinic clinic);
    Task DeleteAsync(Clinic clinic);
    Task SaveChangesAsync();
}

internal interface IReadOnlyClinicRepository
{
    Task<Clinic?> GetByIdAsync(Guid id);
    Task<List<Clinic>> ListAsync();
}


public class Clinic
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Timezone { get; private set; }

    private readonly List<Patient> _patients = new();
    public IReadOnlyCollection<Patient> Patients => _patients;

    public Clinic(Guid id, string name, string timezone)
    {
        Id = id;
        Name = name;
        Timezone = timezone;
    }

    public void AddPatient(string fullName)
    {
        var patient = new Patient(Id, fullName);
        _patients.Add(patient);
    }
}