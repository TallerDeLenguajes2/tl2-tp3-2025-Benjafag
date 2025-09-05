/*
Id
Nombre
Direccion
Telefono
ListadoPedido
----
JornalACobrar()
*/
using EspacioPedidos;
using System.Text.Json.Serialization;
namespace EspacioCadetes;

public class Cadete
{
  private int id;
  private string nombre;
  private string direccion;
  private int telefono;
  private int pedidosEntregados;

  [JsonConstructor]
  public Cadete(int id, string nombre, string direccion, int telefono)
  {
    this.id = id;
    this.nombre = nombre;
    this.direccion = direccion;
    this.telefono = telefono;
  }

  public Cadete(int id, string nombre, string direccion, int telefono, int pedidosEntregados)
  {
    this.id = id;
    this.nombre = nombre;
    this.direccion = direccion;
    this.telefono = telefono;
    this.pedidosEntregados = pedidosEntregados;
  }
  [JsonPropertyName("id")]
  public int Id { get => id; }
  [JsonPropertyName("nombre")]

  public string Nombre { get => nombre; }
  [JsonPropertyName("telefono")]
  public int Telefono { get => telefono; }
  [JsonPropertyName("direccion")]
  public string Direccion { get => direccion; }
  [JsonPropertyName("pedidosEntregados")]
  public int PedidosEntregados { get => pedidosEntregados; }

  public int JornalACobrar()
  {
    return 500 * pedidosEntregados;
  }
  public void PedidoEntregado()
  {
    pedidosEntregados++;
  }
}