using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEC.Application.Seguridad;
using SIGEC.Web.Models;
namespace SIGEC.Web.Controllers;
[Authorize]
public sealed class ModulesController : Controller
{
    [HttpGet("modulos/{id}")]
    public IActionResult Index(string id)
    {
        var module = ModuleCatalog.Find(id);
        if (module is null) return NotFound();
        if (module.Key == "configuracion")
            return User.IsInRole(Roles.Administrador) ? RedirectToAction("Index", "Usuarios") : Forbid();
        return View(module);
    }
}
