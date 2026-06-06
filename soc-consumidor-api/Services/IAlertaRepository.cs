using SocConsumidorApi.Models;

namespace SocConsumidorApi.Services;

public interface IAlertaRepository
{
    void InicializarBaseDatos();
    void GuardarAlerta(Alerta alerta);
    List<Alerta> ObtenerAlertas();
}
