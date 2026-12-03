namespace Reservas.Abstracciones;

public interface IRepositorioSalas
{
    IReadOnlyList<Sala> ObtenerTodas();
    Sala? ObtenerPorId(int id);
}

public interface IRepositorioReservas
{
    IReadOnlyList<Reserva> ObtenerTodas();
    Reserva? ObtenerPorId(int id);
    IReadOnlyList<Reserva> ObtenerPorUsuario(string correo);
    void Agregar(Reserva reserva);
    void Actualizar(Reserva reserva);
}

public interface IRepositorioUsuarios
{
    Usuario? ObtenerPorCorreo(string correo);
    void Agregar(Usuario usuario);
}

public interface IServicioCuentas
{
    Usuario Validar(string correo, string clave);
    void Registrar(string correo, string nombre, string clave, RolUsuario rol);
}

public interface IServicioReservas
{
    IReadOnlyList<Sala> ListarSalas();
    Reserva Obtener(int id, string usuarioCorreo, bool esAdmin);
    Reserva Crear(NuevaReservaDto dto, string usuarioCorreo);
    void Cancelar(int id, string usuarioCorreo, bool esAdmin);
    IReadOnlyList<Reserva> MisReservas(string correo);
    IReadOnlyList<Reserva> Todas();
}