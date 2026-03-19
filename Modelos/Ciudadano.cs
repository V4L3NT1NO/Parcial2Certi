namespace FabioBolivarCiudadanos.Modelos;
using System.Text.Json.Serialization;

public class Ciudadano
{
    public string ci { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string BloodGroup { get; set; }
    public string PersonalAsset { get; set; } = string.Empty;

    public Ciudadano()
    {
        string[] gruposSanguineos = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };

        Random random = new Random();

        BloodGroup = gruposSanguineos[random.Next(gruposSanguineos.Length)];
    }
}