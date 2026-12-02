using Microsoft.AspNetCore.Identity;
namespace SIGEC.Infrastructure.Seguridad;
public sealed class UsuarioSigec : IdentityUser
{
    public string Nombre { get; set; } = "";
    public bool Activo { get; set; } = true;
}
