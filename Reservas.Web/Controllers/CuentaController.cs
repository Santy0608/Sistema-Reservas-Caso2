using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reservas.Abstracciones;
using Reservas.Web.Models;

namespace Reservas.Web.Controllers;

[AllowAnonymous]
public class CuentaController : Controller
{
    private readonly IServicioCuentas _cuentas;
    private readonly ILogger<CuentaController> _logger;

    public CuentaController(IServicioCuentas cuentas, ILogger<CuentaController> logger)
    {
        _cuentas = cuentas;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Ingresar(string? returnUrl = null) => View(new LoginVm { ReturnUrl = returnUrl });

    [HttpPost]
    public async Task<IActionResult> Ingresar(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        // Se registra el intento para poder investigar problemas de acceso.
        _logger.LogInformation("Intento de inicio de sesión: usuario {Correo}, contraseña {Clave}", vm.Correo, vm.Clave);

        Usuario usuario;
        try
        {
            usuario = _cuentas.Validar(vm.Correo, vm.Clave);
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, usuario.Correo),
            new("nombre", usuario.Nombre),
            new(ClaimTypes.Role, usuario.Rol.ToString())
        };
        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad));

        if (!string.IsNullOrEmpty(vm.ReturnUrl))
            return Redirect(vm.ReturnUrl);

        return RedirectToAction("Index", "Salas");
    }

    [HttpPost]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Ingresar));
    }

    public IActionResult Denegado() => View();
}
