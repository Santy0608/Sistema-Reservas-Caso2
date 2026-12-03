using Reservas.Abstracciones;

namespace Reservas.Datos;

public class RepositorioUsuarios : IRepositorioUsuarios
{
    private readonly List<Usuario> _usuarios = new();
    private readonly object _candado = new();
    private int _siguienteId = 1;

    public Usuario? ObtenerPorCorreo(string correo)
    {
        lock (_candado)
            return _usuarios.FirstOrDefault(u => string.Equals(u.Correo, correo, StringComparison.OrdinalIgnoreCase));
    }

    public void Agregar(Usuario usuario)
    {
        lock (_candado)
        {
            usuario.Id = _siguienteId++;
            _usuarios.Add(usuario);
        }
    }
}
