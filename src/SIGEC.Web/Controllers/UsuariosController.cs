using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEC.Application.Seguridad;
using SIGEC.Infrastructure.Seguridad;
using SIGEC.Web.Models;

namespace SIGEC.Web.Controllers;
[Authorize(Policy = "Administracion")]
public sealed class UsuariosController(UserManager<UsuarioSigec> users, SeguridadDbContext db, BitacoraServicio audit) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var rows = new List<UsuarioFila>();
        foreach (var u in await users.Users.OrderBy(x => x.Nombre).ToListAsync())
        {
            var roles = await users.GetRolesAsync(u);
            rows.Add(new(u.Id, u.Nombre, u.Email ?? "", roles.SingleOrDefault() ?? "", u.Activo, await users.IsLockedOutAsync(u)));
        }
        return View(rows);
    }

    [HttpGet]
    public IActionResult Crear() => View(new CrearUsuarioInput());

    [HttpPost]
    public async Task<IActionResult> Crear(CrearUsuarioInput input)
    {
        if (!Roles.EsOperativo(input.Rol)) ModelState.AddModelError(nameof(input.Rol), "Selecciona Auditor o Responsable empresarial.");
        if (!ModelState.IsValid) return View(input);
        await using var tx = await db.Database.BeginTransactionAsync();
        var correo = input.Correo.Trim();
        var user = new UsuarioSigec { Nombre = input.Nombre.Trim(), UserName = correo, Email = correo, Activo = true };
        var result = await users.CreateAsync(user, input.Clave);
        if (result.Succeeded) result = await users.AddToRoleAsync(user, input.Rol);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(input);
        }
        await audit.RegistrarAsync("AltaUsuario", "Correcto", users.GetUserId(User), user.Id);
        await tx.CommitAsync();
        TempData["Mensaje"] = "Usuario registrado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Estado(string id, bool activo)
    {
        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();
        var roles = await users.GetRolesAsync(user);
        if (roles.Count != 1 || !Roles.EsOperativo(roles[0])) return Forbid();
        await using var tx = await db.Database.BeginTransactionAsync();
        user.Activo = activo;
        var result = await users.UpdateSecurityStampAsync(user);
        if (!result.Succeeded) { TempData["Mensaje"] = "No se pudo actualizar el usuario."; return RedirectToAction(nameof(Index)); }
        await audit.RegistrarAsync(activo ? "ActivarUsuario" : "DesactivarUsuario", "Correcto", users.GetUserId(User), user.Id);
        await tx.CommitAsync();
        TempData["Mensaje"] = "Estado actualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> CambiarRol(string id, string rol)
    {
        if (!Roles.EsOperativo(rol)) return BadRequest();
        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();
        var current = await users.GetRolesAsync(user);
        if (current.Count != 1 || !Roles.EsOperativo(current[0])) return Forbid();
        if (current[0] == rol) return RedirectToAction(nameof(Index));
        await using var tx = await db.Database.BeginTransactionAsync();
        var result = await users.RemoveFromRoleAsync(user, current[0]);
        if (result.Succeeded) result = await users.AddToRoleAsync(user, rol);
        if (result.Succeeded) result = await users.UpdateSecurityStampAsync(user);
        if (!result.Succeeded) { TempData["Mensaje"] = "No se pudo cambiar el rol."; return RedirectToAction(nameof(Index)); }
        await audit.RegistrarAsync("CambiarRol", "Correcto", users.GetUserId(User), user.Id);
        await tx.CommitAsync();
        TempData["Mensaje"] = "Rol actualizado. El usuario deberá volver a iniciar sesión.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Bitacora() => View(await db.Bitacora.AsNoTracking().OrderByDescending(x => x.FechaUtc).ThenByDescending(x => x.Id).Take(100).ToListAsync());
}
