/*
Nro
Obs
Cliente
Estado
----
VerDireccionCliente()
VerDatosCliente()
*/
using EspacioClientes;
using System.Text.Json.Serialization;
namespace EspacioPedidos;

public class Pedido
{
  private int nro;
  private string obs;
  private Cliente cliente;
  private EstadoPedido estado;
  private int cadeteAsociado;
  public Pedido(int nro, string obs, Cliente cliente)
  {
    this.nro = nro;
    this.obs = obs;
    this.cliente = cliente;
    this.estado = EstadoPedido.Pendiente;
    this.cadeteAsociado = 0;
  }

  [JsonPropertyName("nro")]
  public int Nro { get => nro; }
  [JsonPropertyName("cadeteAsociado")]
  public int CadeteAsociado { get => cadeteAsociado; }
  [JsonPropertyName("obs")]
  public string Obs { get => obs; }
  [JsonPropertyName("estado")]
  public EstadoPedido Estado { get => estado; }
  public string VerDireccionCliente()
  {
    return $"{cliente.Direccion} | {cliente.DatosReferenciaDireccion}";
  }
  public string VerDatosCliente()
  {
    return $"{cliente.Nombre} | {cliente.Telefono}";
  }
  public void Completado()
  {
    estado = EstadoPedido.Realizado;
  }
  public void AsociarCadete(int idCadete)
  {
    cadeteAsociado = idCadete;
  }
}

public enum EstadoPedido
{
  Pendiente = 0,
  Realizado = 1
}