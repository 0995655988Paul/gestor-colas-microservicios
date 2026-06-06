using Microsoft.Data.Sqlite;
using SocConsumidorApi.Models;

namespace SocConsumidorApi.Services;

public class AlertaRepository : IAlertaRepository
{
    private readonly string _connectionString = "Data Source=data/alertas.db";

    public void InicializarBaseDatos()
    {
        Directory.CreateDirectory("data");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText =
        """
        CREATE TABLE IF NOT EXISTS Alertas (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Tipo TEXT NOT NULL,
            Mensaje TEXT NOT NULL,
            Nivel TEXT NOT NULL,
            Fecha TEXT NOT NULL
        );
        """;

        command.ExecuteNonQuery();
    }

    public void GuardarAlerta(Alerta alerta)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText =
        """
        INSERT INTO Alertas (Tipo, Mensaje, Nivel, Fecha)
        VALUES ($tipo, $mensaje, $nivel, $fecha);
        """;

        command.Parameters.AddWithValue("$tipo", alerta.Tipo);
        command.Parameters.AddWithValue("$mensaje", alerta.Mensaje);
        command.Parameters.AddWithValue("$nivel", alerta.Nivel);
        command.Parameters.AddWithValue("$fecha", alerta.Fecha.ToString("yyyy-MM-dd HH:mm:ss"));

        command.ExecuteNonQuery();
    }

    public List<Alerta> ObtenerAlertas()
    {
        var alertas = new List<Alerta>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Tipo, Mensaje, Nivel, Fecha FROM Alertas ORDER BY Id DESC;";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            alertas.Add(new Alerta
            {
                Id = reader.GetInt32(0),
                Tipo = reader.GetString(1),
                Mensaje = reader.GetString(2),
                Nivel = reader.GetString(3),
                Fecha = DateTime.Parse(reader.GetString(4))
            });
        }

        return alertas;
    }
}
