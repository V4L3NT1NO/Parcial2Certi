using Microsoft.AspNetCore.Mvc;
using FabioBolivarCiudadanos.Modelos;

namespace FabioBolivarCiudadanos.Controllers;



[ApiController]
[Route("api/[controller]")]

public class CiudadanosController : ControllerBase
{

    private static List<Ciudadano> _ciudadanos = new List<Ciudadano>();

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_ciudadanos);
    }

    [HttpGet("{ci}")]
    public IActionResult GetByCi(string ci)
    {
        var ciudadano = _ciudadanos.FirstOrDefault(c => c.ci == ci);

        if (ciudadano == null)
            return NotFound();

        return Ok(ciudadano);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Ciudadano ciudadano)
    {
        _ciudadanos.Add(ciudadano);

        return CreatedAtAction(nameof(GetByCi), new { ci = ciudadano.ci }, ciudadano);
    }

    [HttpPut("{ci}")]
    public IActionResult Update(string ci, [FromBody] Ciudadano ciudadano)
    {
        var index = _ciudadanos.FindIndex(c => c.ci == ci);

        if (index == -1)
            return NotFound();

        _ciudadanos[index] = ciudadano;

        return Ok(ciudadano);
    }


    [HttpDelete("{ci}")]
    public IActionResult Delete(string ci){
        
        var index = _ciudadanos.FindIndex(c => c.ci == ci);

        if(index != -1){

            _ciudadanos.RemoveAt(index);

            return Ok();

        }
        else{

            return NotFound();

        }

        

    }


}