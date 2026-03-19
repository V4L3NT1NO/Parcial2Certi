using Microsoft.AspNetCore.Mvc;
using FabioBolivarCiudadanos.Modelos;
using FabioBolivarCiudadanos.Utils;
using FabioBolivarCiudadanos.Consultores;
using FabioBolivarCiudadanos.Servicios;

namespace FabioBolivarCiudadanos.Controllers;



[ApiController]
[Route("api/[controller]")]

public class CiudadanosController : ControllerBase
{

    

    private readonly csvCiudadanos _csvService;
    private readonly ILogger<CiudadanosController> _logger;
    private readonly AssetService _assetService;

    public CiudadanosController(csvCiudadanos csvService, ILogger<CiudadanosController> logger, AssetService assetService)
    {
        _csvService = csvService;
        _logger = logger;
        _assetService = assetService;


    }

    

    [HttpGet]
    public IActionResult GetAll()
    {
        var listaRespuesta = _csvService.GetAll();

        _logger.LogInformation("Se realizó un GET de {cantidad} ciudadanos", listaRespuesta.Count);


        return Ok(listaRespuesta);
    }

    [HttpGet("{ci}")]
    public IActionResult GetByCi(string ci)
    {

        var ciudadanos = _csvService.GetAll();

        var ciudadano = ciudadanos.FirstOrDefault(c => c.ci == ci);

        if (ciudadano == null){

            _logger.LogWarning("No se encontró un ciudadano con CI {ci}",ci);
             return NotFound();

        }
            
       



        _logger.LogInformation("Se realizó un GET del ciudadano con CI {ci}",ci);
        return Ok(ciudadano);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CiudadanoInput ciudadanoInput)
    {

        var AssetRandom = _assetService.GetrandomAsset().Result;

        

        var ciudadano = new Ciudadano
        {
            ci = ciudadanoInput.ci,
            FirstName = ciudadanoInput.FirstName,
            LastName = ciudadanoInput.LastName,
            PersonalAsset = AssetRandom.Asset
        };
        
        var seCompleto = _csvService.Add(ciudadano);

        if (!seCompleto){

            _logger.LogWarning("No se pudo crear el ciudadano con CI {ci} porque ya existe",ciudadano.ci);
            
            return BadRequest($"No se pudo crear el ciudadano con CI {ciudadano.ci} porque ya existe.");
        }


            

        _logger.LogInformation("Se creó un nuevo ciudadano con CI {ci}",ciudadano.ci);
        return CreatedAtAction(nameof(GetByCi), new { ci = ciudadano.ci }, ciudadano);
    }

    [HttpPut("{ci}")]
    public IActionResult Update(string ci, [FromBody] Ciudadano ciudadano)
    {

        var seCompleto = _csvService.Update(ciudadano);

        if(seCompleto)
        {
            _logger.LogInformation("Se actualizó el ciudadano con CI {ci}",ci);
            return Ok(ciudadano);
        }
        else{
            _logger.LogWarning("No se pudo actualizar el ciudadano con CI {ci} porque no existe",ci);
            
            return NotFound($"No se pudo actualizar el ciudadano con CI {ci} porque no existe");
        } 

       
    }


    [HttpDelete("{ci}")]
    public IActionResult Delete(string ci)
    {
        var eliminado = _csvService.Delete(ci);

        if (!eliminado)
        {
            _logger.LogWarning("No se pudo eliminar el ciudadano con CI {ci} porque no existe",ci);
            return NotFound($"No se pudo eliminar el ciudadano con CI {ci} porque no existe");
        }

        _logger.LogInformation("Se eliminó el ciudadano con CI {ci}",ci);
        return Ok();
    }


}