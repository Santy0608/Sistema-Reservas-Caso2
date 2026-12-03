using Microsoft.AspNetCore.Mvc;
using Reservas.Abstracciones;
using Reservas.Web.Models;

namespace Reservas.Web.Controllers;

public class ReservasController : Controller
{
    private readonly IServicioReservas _servicio;
    private readonly IRepositorioReservas _repoReservas;
    private readonly IRepositorioSalas _repoSalas;

    private string CorreoActual => User.Identity?.Name ?? string.Empty;
    private bool EsAdmin => User.IsInRole(nameof(RolUsuario.Admin));

    public ReservasController(IServicioReservas servicio, IRepositorioReservas repoReservas, IRepositorioSalas repoSalas)
    {
        _servicio = servicio;
        _repoReservas = repoReservas;
        _repoSalas = repoSalas;
    }

    public IActionResult Index() => View(Mapear(_servicio.MisReservas(User.Identity!.Name!)));

    [HttpGet]
    public IActionResult Crear(int? salaId)
    {
        ViewBag.Salas = _repoSalas.ObtenerTodas().Where(s => s.Activa).ToList();
        var inicio = DateTime.Now.AddDays(1).Date.AddHours(9);
        return View(new NuevaReservaVm
        {
            SalaId = salaId ?? 0,
            Inicio = inicio,
            Fin = inicio.AddHours(1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(NuevaReservaVm vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Salas = _repoSalas.ObtenerTodas().Where(s => s.Activa).ToList();
            return View(vm);
        }

        try
        {
            var dto = new NuevaReservaDto(
                vm.SalaId,
                vm.Inicio!.Value,
                vm.Fin!.Value,
                vm.Motivo);

            _servicio.Crear(dto, CorreoActual);
            TempData["Exito"] = "Reserva creada.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.Salas = _repoSalas.ObtenerTodas().Where(s => s.Activa).ToList();
            return View(vm);
        }
        catch (NoEncontradoException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.Salas = _repoSalas.ObtenerTodas().Where(s => s.Activa).ToList();
            return View(vm);
        }
    }



    public IActionResult Detalle(int id)
    {
        try
        {
            var reserva = _servicio.Obtener(id, CorreoActual, EsAdmin);
            return View(MapearUna(reserva));
        }
        catch (AccesoDenegadoException)
        {
            return RedirectToAction("Denegado", "Cuenta");
        }
        catch (NoEncontradoException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancelar(int id)
    {
        try
        {
            _servicio.Cancelar(id, CorreoActual, EsAdmin);
            TempData["Exito"] = "Reserva cancelada.";
        }
        catch (AccesoDenegadoException)
        {
            return RedirectToAction("Denegado", "Cuenta");
        }
        catch (NoEncontradoException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private ReservaVm MapearUna(Reserva r)
    {
        var sala = _repoSalas.ObtenerPorId(r.SalaId);
        return new ReservaVm
        {
            Id = r.Id,
            SalaNombre = sala?.Nombre ?? "Sala desconocida",
            UsuarioCorreo = r.UsuarioCorreo,
            Inicio = r.Inicio,
            Fin = r.Fin,
            Motivo = r.Motivo,
            Estado = r.Estado.ToString()
        };
    }

    private List<ReservaVm> Mapear(IEnumerable<Reserva> reservas) => reservas.Select(MapearUna).ToList();
}
