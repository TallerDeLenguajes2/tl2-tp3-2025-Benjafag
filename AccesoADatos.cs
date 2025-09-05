using System.Text.Json;
using EspacioCadeteria;
using EspacioCadetes;
namespace EspacioAccesoDatos;

public interface IAccesoADatos
{
  Cadeteria CargarCadeteria(string pathCadeteria, string pathCadetes);
  List<Cadete> CargarCadetes(string pathCadetes);
}

public class AccesoADatosJSON : IAccesoADatos
{
  public Cadeteria CargarCadeteria(string pathCadeteria, string pathCadetes)
  {
    string cadeteriaJson = File.ReadAllText(pathCadeteria);
    var cadAux = JsonSerializer.Deserialize<Cadeteria>(cadeteriaJson);
    var cadetes = pathCadetes == "" ? new List<Cadete>() : CargarCadetes(pathCadetes);
    return new Cadeteria(cadAux.Nombre, cadAux.Telefono, cadetes);
  }

  public List<Cadete> CargarCadetes(string pathCadetes)
  {
    string cadetesJson = File.ReadAllText(pathCadetes);
    var cadetes = JsonSerializer.Deserialize<List<Cadete>>(cadetesJson);
    return cadetes;
  }
};

public class AccesoADatosCSV : IAccesoADatos
  {
  public Cadeteria CargarCadeteria(string pathCadeteria, string pathCadetes)
  {
    string[] cadeteriaDatos = File.ReadAllLines(pathCadeteria)[0].Split(',');
    string nombreCadeteria = cadeteriaDatos[0];
    int telefonoCadeteria = int.Parse(cadeteriaDatos[1]);
    var cadetes = CargarCadetes(pathCadetes);
    return new Cadeteria(nombreCadeteria, telefonoCadeteria, cadetes); 
  }

  public List<Cadete> CargarCadetes(string pathCadetes)
  {
    List<Cadete> cadetes = new List<Cadete>();
    foreach (var linea in File.ReadAllLines(pathCadetes))
    {
      var datos = linea.Split(',');
      int id = int.Parse(datos[0]);
      string nombre = datos[1];
      string direccion = datos[2];
      int telefono = int.Parse(datos[3]);
      cadetes.Add(new Cadete(id, nombre, direccion, telefono));
    }
    return cadetes;
  }
  
}