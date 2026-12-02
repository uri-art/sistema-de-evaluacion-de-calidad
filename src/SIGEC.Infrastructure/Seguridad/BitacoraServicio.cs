using SIGEC.Domain;
namespace SIGEC.Infrastructure.Seguridad;
public sealed class BitacoraServicio(SeguridadDbContext db)
{
    public async Task RegistrarAsync(string accion, string resultado, string? actor = null, string? objetivo = null)
    {
        db.Bitacora.Add(new EventoBitacora { Accion = accion, Resultado = resultado, UsuarioId = actor, ObjetivoId = objetivo });
        await db.SaveChangesAsync();
    }
}
