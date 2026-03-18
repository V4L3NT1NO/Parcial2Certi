namespace FabioBolivarConsultores.Servicios;
using FabioBolivarConsultores.Consultores;
using System.Text.Json;

public class AssetService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AssetService> _Logger;
    private const string Url = "https://api.restful-api.dev/objects";

    public AssetService(IHttpClientFactory httpClientFactory, ILogger<AssetService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _Logger = logger;
    }
    public AssetApiInfo GetrandomAsset(){
        var Assets = GetAssetsFromApi().Result;
        if(Assets.Count == 0)
        {
            _Logger.LogWarning("No se pudieron obtener objetos desde la API de Assets para seleccionar uno aleatorio");
            return new AssetApiInfo { Asset = "Desconocido" };
        }
        var random = new Random();
        var randomIndex = random.Next(Assets.Count);
        var selectedAsset = Assets[randomIndex];
        _Logger.LogInformation("Se seleccionó aleatoriamente el objeto {asset} de la API de Assets", selectedAsset.Asset);
        return selectedAsset;
    }

    public async Task<List<AssetApiInfo>> GetAssetsFromApi()
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(Url);

            if (response.IsSuccessStatusCode)
            {



                var content = await response.Content.ReadAsStringAsync();
                var assets = JsonSerializer.Deserialize<List<AssetApiInfo>>(content);




                _Logger.LogInformation("Se obtuvieron {cantidad} objetos desde la API de Assets", assets?.Count ?? 0);



                return assets ?? new List<AssetApiInfo>();
            }
            else
            {
                _Logger.LogError("Error al obtener objetos desde la API de Assets. Status Code: {statusCode}", response.StatusCode);
                return new List<AssetApiInfo>();
            }
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Excepción al obtener objetos desde la API de Assets");
            return new List<AssetApiInfo>();
        }
    }
}