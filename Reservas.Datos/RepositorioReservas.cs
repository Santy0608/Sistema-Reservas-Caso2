using Reservas.Abstracciones;

namespace Reservas.Datos;

/// <summary>Reservas guardadas en una lista en memoria.</summary>
public class RepositorioReservas : IRepositorioReservas
{
    private readonly List<Reserva> _reservas = new();
    private readonly object _candado = new();
    private int _siguienteId = 1;

    public IReadOnlyList<Reserva> ObtenerTodas()
    {
        lock (_candado) return _reservas.ToList();
    }

    public Reserva? ObtenerPorId(int id)
    {
        lock (_candado) return _reservas.FirstOrDefault(r => r.Id == id);
    }

    public IReadOnlyList<Reserva> ObtenerPorUsuario(string correo)
    {
        lock (_candado)
            return _reservas.Where(r => string.Equals(r.UsuarioCorreo, correo, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public void Agregar(Reserva reserva)
    {
        lock (_candado)
        {
            reserva.Id = _siguienteId++;
            _reservas.Add(reserva);
        }
    }

    public void Actualizar(Reserva reserva)
    {
        lock (_candado)
        {
            var indice = _reservas.FindIndex(r => r.Id == reserva.Id);
            if (indice >= 0) _reservas[indice] = reserva;
        }
    }
}
