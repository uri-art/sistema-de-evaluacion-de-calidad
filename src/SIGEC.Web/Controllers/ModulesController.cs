using Microsoft.AspNetCore.Mvc;
using SIGEC.Web.Models;

namespace SIGEC.Web.Controllers;

public sealed class ModulesController : Controller
{
    [HttpGet("modulos/{id}")]
    public IActionResult Index(string id)
    {
        var module = ModuleCatalog.Find(id);
        return module is null ? NotFound() : View(module);
    }
}
