using System.Security.Cryptography;
using System.Text;

namespace Reservas.Abstracciones;

/// <summary>Hash de contraseñas para guardarlas en la lista de usuarios.</summary>
public static class HasherClave
{
    public static string Hashear(string clave)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(clave));
        return Convert.ToHexString(bytes);
    }

    public static bool Verificar(string clave, string almacenado) => Hashear(clave) == almacenado;
}
