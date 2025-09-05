/*
Nombre
Direccion
Telefono
DatosReferenciaDireccion
*/
using System.Text.Json.Serialization;
namespace EspacioClientes;

public class Cliente
{
  private string nombre;
  private string direccion;
  private int telefono;
  private string datosReferenciaDireccion;

  public Cliente(string nombre, string direccion, int telefono, string datosReferenciaDireccion)
  {
    this.nombre = nombre;
    this.direccion = direccion;
    this.telefono = telefono;
    this.datosReferenciaDireccion = datosReferenciaDireccion;
  }

  [JsonPropertyName("nombre")]
  public string Nombre { get => nombre;  }
  [JsonPropertyName("direccion")]
  public string Direccion { get => direccion;  }
  [JsonPropertyName("telefono")]
  public int Telefono { get => telefono;  }
  [JsonPropertyName("datosReferenciaDireccion")]
  public string DatosReferenciaDireccion { get => datosReferenciaDireccion;  }
}