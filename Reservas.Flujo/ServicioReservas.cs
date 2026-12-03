using Reservas.Abstracciones;

namespace Reservas.Flujo;

public class ServicioReservas : IServicioReservas
{
    private readonly IRepositorioReservas _reservas;
    private readonly IRepositorioSalas _salas;

    private readonly TimeProvider _reloj;

    public ServicioReservas(IRepositorioReservas reservas, IRepositorioSalas salas, TimeProvider reloj)
    {
        _reservas = reservas;
        _salas = salas;
        _reloj = reloj;
    }

    public IReadOnlyList<Sala> ListarSalas() => _salas.ObtenerTodas();


    private Reserva ObtenerYValidarAcceso(int id, string usuarioCorreo, bool esAdmin)
    {
        var reserva = _reservas.ObtenerPorId(id)
            ?? throw new NoEncontradoException("Reserva", id);

        var esDueno = string.Equals(reserva.UsuarioCorreo, usuarioCorreo, StringComparison.OrdinalIgnoreCase);
        if (!esAdmin && !esDueno)
            throw new AccesoDenegadoException();

        return reserva;
    }

    public Reserva Obtener(int id, string usuarioCorreo, bool esAdmin) =>
        ObtenerYValidarAcceso(id, usuarioCorreo, esAdmin);

    public void Cancelar(int id, string usuarioCorreo, bool esAdmin)
    {
        var reserva = ObtenerYValidarAcceso(id, usuarioCorreo, esAdmin);
        reserva.Estado = EstadoReserva.Cancelada;
        _reservas.Actualizar(reserva);
    }

    public IReadOnlyList<Reserva> MisReservas(string correo) =>
        _reservas.ObtenerPorUsuario(correo).OrderBy(r => r.Inicio).ToList();

    public IReadOnlyList<Reserva> Todas() => _reservas.ObtenerTodas().OrderBy(r => r.Inicio).ToList();

    public Reserva Crear(NuevaReservaDto dto, string usuarioCorreo)
    {
        if (string.IsNullOrWhiteSpace(usuarioCorreo))
            throw new ReglaNegocioException("El usuario de la reserva es obligatorio.");

        var sala = _salas.ObtenerPorId(dto.SalaId)
            ?? throw new NoEncontradoException("Sala", dto.SalaId);

        if (!sala.Activa)
            throw new ReglaNegocioException("La sala seleccionada no está disponible.");

        if (dto.Fin <= dto.Inicio)
            throw new ReglaNegocioException("La hora de fin debe ser posterior a la hora de inicio.");

        var ahoraLocal = _reloj.GetLocalNow().DateTime;
        if (dto.Inicio < ahoraLocal)
            throw new ReglaNegocioException("No se pueden crear reservas en el pasado.");

        var motivoLimpio = dto.Motivo?.Trim() ?? string.Empty;
        if (motivoLimpio.Length is < 3 or > 200)
            throw new ReglaNegocioException("El motivo debe tener entre 3 y 200 caracteres.");

        var haySolapamiento = _reservas.ObtenerTodas().Any(r =>
            r.SalaId == dto.SalaId
            && r.Estado == EstadoReserva.Confirmada
            && dto.Inicio < r.Fin
            && dto.Fin > r.Inicio);

        if (haySolapamiento)
            throw new ReglaNegocioException("La sala ya está reservada en ese horario.");

        var reserva = new Reserva
        {
            SalaId = dto.SalaId,
            UsuarioCorreo = usuarioCorreo.Trim(),
            Inicio = dto.Inicio,
            Fin = dto.Fin,
            Motivo = motivoLimpio,
            Estado = EstadoReserva.Confirmada
        };

        _reservas.Agregar(reserva);
        return reserva;
    }
}
