/*
Nombre
Telefono
ListadoCadetes
*/
using System.Data.Common;
using EspacioCadetes;
using EspacioClientes;
using EspacioPedidos;
using System.Text.Json.Serialization;
namespace EspacioCadeteria;

public class Cadeteria
{
  private string nombre;
  private int telefono;
  private List<Cadete> listadoCadetes;
  private List<Pedido> listadoPedidos;
  private int cantPedidos;
  private int cantCadetes;
  [JsonConstructor]
  public Cadeteria(string nombre, int telefono, List<Cadete> listadoCadetes)
  {
    this.nombre = nombre;
    this.telefono = telefono;
    this.listadoCadetes = listadoCadetes;
    this.listadoPedidos = new List<Pedido>();
    this.cantPedidos = listadoPedidos.Count;
    this.cantCadetes = listadoCadetes.Count;
  }

  public Cadeteria(string nombre, int telefono)
  {
    this.nombre = nombre;
    this.telefono = telefono;
    this.listadoCadetes = new List<Cadete>();
    this.listadoPedidos = new List<Pedido>();
    this.cantCadetes = listadoCadetes.Count;
    this.cantPedidos = listadoPedidos.Count;
  }

  [JsonPropertyName("nombre")]
  public string Nombre { get => nombre; }
  [JsonPropertyName("telefono")]
  public int Telefono { get => telefono; }
  [JsonPropertyName("listadoCadetes")]
  public List<Cadete> ListadoCadetes { get => listadoCadetes; }
  [JsonPropertyName("listadoPedidos")]
  public List<Pedido> ListadoPedidos { get => listadoPedidos; }

  public void DarAltaPedido(string obs, string nombreCliente, string direccionCliente, int telefonoCliente, string datosReferenciaDireccionCliente)
  {
    Cliente nuevoCliente = new Cliente(nombreCliente, direccionCliente, telefonoCliente, datosReferenciaDireccionCliente);
    cantPedidos++;
    Pedido nuevoPedido = new Pedido(cantPedidos, obs, nuevoCliente);
    listadoPedidos.Add(nuevoPedido);
  }
  public bool AsignarPedido(int nroPedido, int idCadete)
  {
    Pedido p = listadoPedidos.Find(p => p.Nro == nroPedido);
    if (p != null)
    {
      p.AsociarCadete(idCadete);
      return true;
    }
    return false;
  }
  public bool ReasignarPedido(int nroPedido, int nuevoCadete)
  {
    Pedido pedido = listadoPedidos.Find(p => p.Nro == nroPedido);
    if (pedido == null || pedido.Estado == EstadoPedido.Realizado)
      return false;
    AsignarPedido(nroPedido, nuevoCadete);
    return true;
  }
  public void ContratarCadete(string nombre, string direccion, int telefono)
  {
    cantCadetes++;
    int id = cantCadetes;
    Cadete nuevoCadete;
    nuevoCadete = new Cadete(id, nombre, direccion, telefono);
    listadoCadetes.Add(nuevoCadete);
  }
  public bool PedidoCompletado(int nroPedido)
  {
    Pedido pedido = listadoPedidos.Find(pedido => pedido.Nro == nroPedido);
    if (pedido != null)
    {
      pedido.Completado();
      Cadete cadete = listadoCadetes.Find(c => c.Id == pedido.CadeteAsociado);
      cadete.PedidoEntregado();
      return true;
    }
    return false;
  }
}