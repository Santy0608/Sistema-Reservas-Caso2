using Reservas.Abstracciones;

namespace Reservas.Datos;

/// <summary>Salas de ejemplo en memoria. Es de solo lectura, por eso no necesita candado.</summary>
public class RepositorioSalas : IRepositorioSalas
{
    private readonly List<Sala> _salas = new()
    {
        new Sala { Id = 1, Nombre = "Sala A101", Capacidad = 20 },
        new Sala { Id = 2, Nombre = "Sala A102", Capacidad = 12 },
        new Sala { Id = 3, Nombre = "Laboratorio 2", Capacidad = 30 },
        new Sala { Id = 4, Nombre = "Auditorio (en mantenimiento)", Capacidad = 120, Activa = false }
    };

    private readonly object _candado = new();


    public IReadOnlyList<Sala> ObtenerTodas()
    {
        lock (_candado)
        {
            return _salas.ToList();
        }
    }

    public Sala? ObtenerPorId(int id)
    {
        lock(_candado)
        {
            return _salas.FirstOrDefault(s => s.Id == id);
        }
    }
}
