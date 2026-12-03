using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Reservas.Web.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    public IActionResult Error() => View();
}
