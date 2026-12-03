using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reservas.Abstracciones;
using Reservas.Web.Models;

namespace Reservas.Web.Controllers;

[Authorize(Roles = nameof(RolUsuario.Admin))]
public class AdminController : Controller
{
    private readonly IServicioReservas _servicio;

    public AdminController(IServicioReservas servicio) => _servicio = servicio;

    public IActionResult Reservas()
    {
        var salas = _servicio.ListarSalas().ToDictionary(s => s.Id, s => s.Nombre);
        var lista = _servicio.Todas().Select(r => new ReservaVm
        {
            Id = r.Id,
            SalaNombre = salas.GetValueOrDefault(r.SalaId, "Sala desconocida"),
            UsuarioCorreo = r.UsuarioCorreo,
            Inicio = r.Inicio,
            Fin = r.Fin,
            Motivo = r.Motivo,
            Estado = r.Estado.ToString()
        }).ToList();
        return View(lista);
    }
}
