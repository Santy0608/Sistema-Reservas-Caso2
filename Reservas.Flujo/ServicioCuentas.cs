using Reservas.Abstracciones;

namespace Reservas.Flujo;

public class ServicioCuentas : IServicioCuentas
{
    private readonly IRepositorioUsuarios _usuarios;

    public ServicioCuentas(IRepositorioUsuarios usuarios) => _usuarios = usuarios;

    public Usuario Validar(string correo, string clave)
    {
        var correoNormalizado = correo?.Trim() ?? string.Empty;
        var usuario = _usuarios.ObtenerPorCorreo(correoNormalizado)
            ?? throw new ReglaNegocioException("El usuario no existe.");

        if (string.IsNullOrEmpty(clave) || !HasherClave.Verificar(clave, usuario.ClaveHash))
            throw new ReglaNegocioException("La contraseña es incorrecta.");

        return usuario;
    }

    public void Registrar(string correo, string nombre, string clave, RolUsuario rol)
    {
        var correoNormalizado = correo?.Trim() ?? string.Empty;
        var nombreNormalizado = nombre?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(correoNormalizado))
            throw new ReglaNegocioException("El correo es obligatorio.");

        if (string.IsNullOrWhiteSpace(nombreNormalizado))
            throw new ReglaNegocioException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(clave))
            throw new ReglaNegocioException("La contraseña es obligatoria.");

        if (_usuarios.ObtenerPorCorreo(correoNormalizado) is not null)
            return;

        _usuarios.Agregar(new Usuario
        {
            Correo = correoNormalizado,
            Nombre = nombreNormalizado,
            ClaveHash = HasherClave.Hashear(clave),
            Rol = rol
        });
    }
}
