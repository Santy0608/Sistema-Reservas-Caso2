using System.ComponentModel.DataAnnotations;

namespace Reservas.Abstracciones;

public enum RolUsuario { Estudiante, Admin }

public enum EstadoReserva { Confirmada, Cancelada }

public class Usuario
{
    public int Id { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string ClaveHash { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
}

public class Sala
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Capacidad { get; set; }
    public bool Activa { get; set; } = true;
}

public class Reserva
{
    public int Id { get; set; }
    [Range(1, int.MaxValue)]
    public int SalaId { get; set; }
    public string UsuarioCorreo { get; set; } = string.Empty;
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    [Required, StringLength(200, MinimumLength = 3)]
    public string Motivo { get; set; } = string.Empty;
    public EstadoReserva Estado { get; set; } = EstadoReserva.Confirmada;
}
