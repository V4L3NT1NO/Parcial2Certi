namespace FabioBolivarConsultores.Consultores;
using System.Text.Json.Serialization;


public class AssetApiInfo
{
    [JsonPropertyName("name")]
    public string Asset {get; set;} = string.Empty;
}