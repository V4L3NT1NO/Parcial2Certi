namespace FabioBolivarCiudadanos.Utils;
using System.Text;
using FabioBolivarCiudadanos.Modelos;

public class csvCiudadanos
{
    private readonly string _pathFile = "ciudadanosInfo.csv";
    private readonly object _fileLock = new object();
    private readonly ILogger<csvCiudadanos> _logger;

    public csvCiudadanos(ILogger<csvCiudadanos> logger)
    {
        _logger = logger;
        lock (_fileLock)
        {
            if(!File.Exists(_pathFile))
            {
                var header = "ci,FirstName,LastName,BloodGroup,PersonalAsset" + Environment.NewLine;
                File.WriteAllText(_pathFile,header,Encoding.UTF8);
            }
        }
    }

    public List<Ciudadano> GetAll()
    {
        lock (_fileLock)
        {
            var ciudadanos = new List<Ciudadano>();

            var lineas = File.ReadAllLines(_pathFile).Skip(1);

            foreach(var linea in lineas)
            {
                var data = linea.Split(',');
                ciudadanos.Add(new Ciudadano
                {
                    ci = data[0],
                    FirstName = data[1],
                    LastName = data[2],
                    BloodGroup = data[3],
                    PersonalAsset = data[4]
                });
            }
            _logger.LogInformation("Se leyeron {cantidad} ciudadanos del archivo CSV", ciudadanos.Count);

            return ciudadanos;
        }
    }

    public bool Add(Ciudadano nuevo)
    {
        lock (_fileLock)
        {
            var listaActual = GetAll();
            if (listaActual.Any(c => c.ci == nuevo.ci))
            {
                _logger.LogWarning("No se puedo agregar el Ciudadano con CI {ci} al CSV porque ya existe", nuevo.ci);
                return false; 
            }

            var line = $"{nuevo.ci},{nuevo.FirstName},{nuevo.LastName},{nuevo.BloodGroup},{nuevo.PersonalAsset}" + Environment.NewLine;
            File.AppendAllText(_pathFile, line, Encoding.UTF8);
            _logger.LogInformation("Se agregó el Ciudadano con CI {ci} al CSV", nuevo.ci);
            return true; 
        }
    }

    public bool Update(Ciudadano ciudadanoActualizado)
    {
        lock (_fileLock)
        {
            var lista = GetAll();

            var index = lista.FindIndex(elemento => elemento.ci == ciudadanoActualizado.ci);

            if(index == -1){
                _logger.LogWarning("No se puedo actualizar el ciudadano con CI {ci} porque no existe en el CSV",ciudadanoActualizado.ci);

                return false;

            } 

            lista[index] = ciudadanoActualizado;

            SaveAll(lista);
            _logger.LogInformation("Se actualizó el ciudadano con CI {ci} en el CSV",ciudadanoActualizado.ci);
            return true;
        }
    }

    private void SaveAll(List<Ciudadano> lista)
    {
        var stringBuilder = new StringBuilder();

        stringBuilder.AppendLine("ci,FirstName,LastName,BloodGroup,PersonalAsset");
        foreach(var ciudadano in lista)
        {
            stringBuilder.AppendLine($"{ciudadano.ci},{ciudadano.FirstName},{ciudadano.LastName},{ciudadano.BloodGroup},{ciudadano.PersonalAsset}");
        }
        File.WriteAllText(_pathFile,stringBuilder.ToString(),Encoding.UTF8);
    }

    public bool Delete(string ci)
    {
        lock (_fileLock)
        {
            var lista = GetAll();

            var ciudadanoAEliminar = lista.FirstOrDefault(c => c.ci == ci);
            if (ciudadanoAEliminar == null)
            {
                _logger.LogWarning("No se puedo eliminar el ciudadano con CI {ci} porque no existe en el CSV",ci);
                return false;
            }

            lista.Remove(ciudadanoAEliminar);
            SaveAll(lista);

            _logger.LogInformation("Se eliminó el ciudadano con CI {ci} del CSV",ci);
            return true;
        }
    }
}