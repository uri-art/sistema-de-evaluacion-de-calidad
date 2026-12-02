using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SIGEC.Application.Seguridad;
using SIGEC.Infrastructure.Seguridad;
using SIGEC.Web.Models;

namespace SIGEC.Web.Controllers;
[Authorize]
public sealed class AccountController(UserManager<UsuarioSigec> users, SignInManager<UsuarioSigec> signIn, BitacoraServicio audit) : Controller
{
    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new LoginInput { ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null });
    }

    [AllowAnonymous, HttpPost, EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginInput input)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        if (!ModelState.IsValid) return View(input);
        var user = await users.FindByEmailAsync(input.Correo.Trim());
        if (user is not null && user.Activo && (await users.GetRolesAsync(user)).Any(r => Roles.Todos.Contains(r)))
        {
            var result = await signIn.PasswordSignInAsync(user, input.Clave, isPersistent: false, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                await audit.RegistrarAsync("InicioSesion", "Correcto", user.Id);
                return Url.IsLocalUrl(input.ReturnUrl) ? LocalRedirect(input.ReturnUrl!) : RedirectToAction("Index", "Home");
            }
        }
        await audit.RegistrarAsync("InicioSesion", "Rechazado");
        ModelState.AddModelError("", "No fue posible iniciar sesión. Verifica tus datos o consulta al administrador.");
        return View(input);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        var id = users.GetUserId(User);
        await signIn.SignOutAsync();
        await audit.RegistrarAsync("CierreSesion", "Correcto", id);
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Denegado()
    {
        Response.StatusCode = 403;
        return View();
    }

    [HttpGet]
    public IActionResult CambiarClave() => View(new CambiarClaveInput());

    [HttpPost]
    public async Task<IActionResult> CambiarClave(CambiarClaveInput input)
    {
        if (!ModelState.IsValid) return View(input);
        var user = await users.GetUserAsync(User);
        if (user is null || !user.Activo) return Challenge();
        var result = await users.ChangePasswordAsync(user, input.Actual, input.Nueva);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(input);
        }
        await signIn.SignOutAsync();
        await audit.RegistrarAsync("CambioClave", "Correcto", user.Id);
        TempData["Mensaje"] = "Contraseña actualizada. Inicia sesión nuevamente.";
        return RedirectToAction(nameof(Login));
    }
}
