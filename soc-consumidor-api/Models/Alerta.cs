namespace SocConsumidorApi.Models;

public class Alerta
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public string Nivel { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}
