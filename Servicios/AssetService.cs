namespace FabioBolivarCiudadanos.Servicios;
using FabioBolivarCiudadanos.Consultores;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

public class AssetService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AssetService> _Logger;
    private readonly string Url;

    public AssetService(IHttpClientFactory httpClientFactory, ILogger<AssetService> logger, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _Logger = logger;
        Url = config["AssetServiceConfig:Url"] ?? "https://api.restful-api.dev/objects";
    }
    public async Task<AssetApiInfo> GetrandomAsset()
    {
        var Assets = await GetAssetsFromApi(); 
        
        if(Assets.Count == 0)
        {
            _Logger.LogWarning("No se pudieron obtener objetos de la API externa. Usando fallback.");
            return new AssetApiInfo { Asset = "Desconocido" };
        }

        var randomIndex = Random.Shared.Next(Assets.Count);
        var selectedAsset = Assets[randomIndex];

        _Logger.LogInformation("Se seleccionó aleatoriamente: {asset}", selectedAsset.Asset);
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