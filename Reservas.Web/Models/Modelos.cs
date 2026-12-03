using System.ComponentModel.DataAnnotations;

namespace Reservas.Web.Models;

public class LoginVm
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [Display(Name = "Correo")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [Display(Name = "Contraseña")]
    public string Clave { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

/// <summary>Datos del formulario de reserva.</summary>
public class NuevaReservaVm
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una sala.")]
    [Display(Name = "Sala")]
    public int SalaId { get; set; }

    [Required(ErrorMessage = "La hora de inicio es obligatoria.")]
    [Display(Name = "Inicio")]
    public DateTime? Inicio { get; set; }

    [Required(ErrorMessage = "La hora de fin es obligatoria.")]
    [Display(Name = "Fin")]
    public DateTime? Fin { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "El motivo debe tener entre 3 y 200 caracteres.")]
    [Display(Name = "Motivo")]
    public string Motivo { get; set; } = string.Empty;
}

/// <summary>Una reserva lista para mostrarse en una vista.</summary>
public class ReservaVm
{
    public int Id { get; set; }
    public string SalaNombre { get; set; } = string.Empty;
    public string UsuarioCorreo { get; set; } = string.Empty;
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
}
