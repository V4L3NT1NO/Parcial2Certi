namespace FabioBolivarCiudadanos.Modelos;
using System.Text.Json.Serialization;

public class Ciudadano
{
    public string ci { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string BloodGroup { get; set; }
    public string PersonalAsset { get; set; }

    public Ciudadano()
    {
        string[] gruposSanguineos = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
        string[] modelosPC = { "MacBook Pro M3", "Dell XPS 15", "HP Spectre x360", "Lenovo Legion 5", "ASUS ROG Zephyrus" };

        Random random = new Random();

        BloodGroup = gruposSanguineos[random.Next(gruposSanguineos.Length)];
        PersonalAsset = modelosPC[random.Next(modelosPC.Length)];
    }
}