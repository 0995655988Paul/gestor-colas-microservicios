using ProductorApi.Models;

namespace ProductorApi.Services;

public interface IMessagePublisher
{
    void PublicarAlerta(Alerta alerta);
}
