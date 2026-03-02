using NoShow.SharedKernel;

namespace NoShow.Clinic.Domain;

public class Clinic : BaseEntity
{
    private Clinic()
    {
    } // EF

    public Clinic(string name, string timezone)
    {
        Name = name;
        Timezone = timezone;
        SettingsJson = "{}";
    }

    public string Name { get; private set; }
    public string Timezone { get; private set; }
    public string SettingsJson { get; private set; }

    public void UpdateSettings(string settingsJson)
    {
        SettingsJson = settingsJson;
    }
}