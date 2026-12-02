using System.ComponentModel.DataAnnotations;
namespace SIGEC.Web.Models;
public sealed class LoginInput
{
    [Required(ErrorMessage = "Escribe el correo."), EmailAddress(ErrorMessage = "Correo inválido."), StringLength(256)]
    [Display(Name = "Correo electrónico")] public string Correo { get; set; } = "";
    [Required(ErrorMessage = "Escribe la contraseña."), StringLength(128), DataType(DataType.Password)]
    [Display(Name = "Contraseña")] public string Clave { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
public sealed class CrearUsuarioInput
{
    [Required, StringLength(150, MinimumLength = 2)] [Display(Name = "Nombre completo")] public string Nombre { get; set; } = "";
    [Required, EmailAddress, StringLength(256)] [Display(Name = "Correo electrónico")] public string Correo { get; set; } = "";
    [Required, StringLength(128, MinimumLength = 12), DataType(DataType.Password)] [Display(Name = "Contraseña inicial")] public string Clave { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Clave), ErrorMessage = "Las contraseñas no coinciden.")] [Display(Name = "Confirmar contraseña")] public string Confirmacion { get; set; } = "";
    [Required] [Display(Name = "Rol")] public string Rol { get; set; } = "";
}
public sealed class CambiarClaveInput
{
    [Required, StringLength(128), DataType(DataType.Password)] [Display(Name = "Contraseña actual")] public string Actual { get; set; } = "";
    [Required, StringLength(128, MinimumLength = 12), DataType(DataType.Password)] [Display(Name = "Nueva contraseña")] public string Nueva { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Nueva), ErrorMessage = "Las contraseñas no coinciden.")] [Display(Name = "Confirmar nueva contraseña")] public string Confirmacion { get; set; } = "";
}
public sealed record UsuarioFila(string Id, string Nombre, string Correo, string Rol, bool Activo, bool Bloqueado);
