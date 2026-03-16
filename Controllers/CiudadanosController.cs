using Microsoft.AspNetCore.Mvc;
using FabioBolivarCiudadanos.Models;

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

        var ciudadanos = _ciudadanos.FirstOrDefault(c => c.ci == ci);
        
        return Ok(ciudadanos);
    }


    [HttpPost]
    public IActionResult Create(){

        var ciudadano = new Ciudadano
        {
            ci = "123132",
            FirstName = "Fabio",
            LastName = "Bolivar",
            BloodGroup = "A+",
            PersonalAsset = "Mi Casa"
        };

        _ciudadanos.Add(ciudadano);

        return Ok(_ciudadanos);


    }

    [HttpPut("{ci}")]
    public IActionResult Update(String ci, Ciudadano ciudadano){
        var index = _ciudadanos.FindIndex(c => c.ci == ci);
        if(index != -1){

            _ciudadanos[index] = ciudadano;

            return Ok(ciudadano);
        }
        else{

            return NotFound();

        }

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