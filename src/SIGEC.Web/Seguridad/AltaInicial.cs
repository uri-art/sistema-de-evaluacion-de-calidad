using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SIGEC.Application.Seguridad;
using SIGEC.Infrastructure.Seguridad;
namespace SIGEC.Web.Seguridad;
public static class AltaInicial
{
    public static async Task EjecutarAsync(IServiceProvider services)
    {
        if (Console.IsInputRedirected) throw new InvalidOperationException("Usa una terminal interactiva.");
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SeguridadDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioSigec>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var audit = scope.ServiceProvider.GetRequiredService<BitacoraServicio>();
        foreach (var rol in Roles.Todos)
            if (!await roles.RoleExistsAsync(rol)) throw new InvalidOperationException("Ejecuta primero database/02-seguridad.sql.");
        if ((await users.GetUsersInRoleAsync(Roles.Administrador)).Count != 0)
        {
            Console.WriteLine("Ya existe un administrador. No se realizaron cambios.");
            return;
        }
        Console.Write("Nombre del administrador: ");
        var nombre = (Console.ReadLine() ?? "").Trim();
        Console.Write("Correo (usuario de acceso): ");
        var correo = (Console.ReadLine() ?? "").Trim();
        if (nombre.Length is < 2 or > 150 || correo.Length > 256 || !new EmailAddressAttribute().IsValid(correo) || correo.Length == 0)
            throw new InvalidOperationException("Nombre o correo inválido.");
        Console.Write("Contraseña (12 caracteres como mínimo, mayúscula, minúscula, número y símbolo): ");
        var clave = LeerClave();
        Console.Write("Confirma la contraseña: ");
        if (clave != LeerClave()) throw new InvalidOperationException("Las contraseñas no coinciden.");
        if (clave.Length > 128) throw new InvalidOperationException("Contraseña demasiado larga.");
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if ((await users.GetUsersInRoleAsync(Roles.Administrador)).Count != 0)
            throw new InvalidOperationException("Ya existe un administrador.");
        var user = new UsuarioSigec { Nombre = nombre, UserName = correo, Email = correo, Activo = true };
        Comprobar(await users.CreateAsync(user, clave));
        Comprobar(await users.AddToRoleAsync(user, Roles.Administrador));
        await audit.RegistrarAsync("AltaAdministradorInicial", "Correcto", user.Id, user.Id);
        await tx.CommitAsync();
        Console.WriteLine("Administrador creado correctamente. Inicia SIGEC con F5.");
    }
    private static void Comprobar(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException(string.Join(" | ", result.Errors.Select(x => x.Description)));
    }
    private static string LeerClave()
    {
        var value = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return value.ToString(); }
            if (key.Key == ConsoleKey.Backspace) { if (value.Length > 0) value.Length--; }
            else if (!char.IsControl(key.KeyChar)) { if (value.Length >= 128) throw new InvalidOperationException("Contraseña demasiado larga."); value.Append(key.KeyChar); }
        }
    }
}
