using Microsoft.AspNetCore.Mvc;
using Reservas.Abstracciones;

namespace Reservas.Web.Controllers;

public class SalasController : Controller
{
    private readonly IServicioReservas _servicio;

    public SalasController(IServicioReservas servicio) => _servicio = servicio;

    public IActionResult Index() => View(_servicio.ListarSalas());
}
