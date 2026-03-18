using Microsoft.AspNetCore.Mvc;
using FabioBolivarCiudadanos.Modelos;
using FabioBolivarCiudadanos.Utils;

namespace FabioBolivarCiudadanos.Controllers;



[ApiController]
[Route("api/[controller]")]

public class CiudadanosController : ControllerBase
{

    

    private readonly csvCiudadanos _csvService;

    public CiudadanosController(csvCiudadanos csvService)
    {
        _csvService = csvService;
       
    }

    

    [HttpGet]
    public IActionResult GetAll()
    {
        var listaRespuesta = _csvService.GetAll();

        return Ok(listaRespuesta);
    }

    [HttpGet("{ci}")]
    public IActionResult GetByCi(string ci)
    {

        var ciudadanos = _csvService.GetAll();

        var ciudadano = ciudadanos.FirstOrDefault(c => c.ci == ci);

        if (ciudadano == null)
            return NotFound();

        return Ok(ciudadano);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CiudadanoInput ciudadanoInput)
    {

        var ciudadano = new Ciudadano
        {
            ci = ciudadanoInput.ci,
            FirstName = ciudadanoInput.FirstName,
            LastName = ciudadanoInput.LastName
        };
        
        var seCompleto = _csvService.Add(ciudadano);

        if (!seCompleto)
            return BadRequest();

        return CreatedAtAction(nameof(GetByCi), new { ci = ciudadano.ci }, ciudadano);
    }

    [HttpPut("{ci}")]
    public IActionResult Update(string ci, [FromBody] Ciudadano ciudadano)
    {

        var seCompleto = _csvService.Update(ciudadano);

        if(seCompleto) return Ok(ciudadano);
        else return NotFound();

       
    }


    [HttpDelete("{ci}")]
    public IActionResult Delete(string ci)
    {
        var eliminado = _csvService.Delete(ci);

        if (!eliminado)
        {
            return NotFound();
        }

        return Ok();
    }


}