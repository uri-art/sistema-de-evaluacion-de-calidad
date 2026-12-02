using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SIGEC.Application;
namespace SIGEC.Web.Controllers;
public sealed class HomeController(IServiceProvider services, IWebHostEnvironment environment) : Controller
{
    public IActionResult Index() => View();
    [HttpGet, Authorize(Policy = "Administracion")]
    public async Task<IActionResult> Conexion(CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        var diagnostic = services.GetService<IConexionDiagnostico>();
        if (diagnostic is null) return Json(new { conectado = false, mensaje = "Configura SigecDb en User Secrets." });
        var connected = await diagnostic.VerificarAsync(cancellationToken);
        return Json(new { conectado = connected, mensaje = connected ? "SQL Server conectado." : "No se pudo conectar a SQL Server." });
    }
    [AllowAnonymous]
    public IActionResult Error() => Problem("Ocurrió un error.");
}
