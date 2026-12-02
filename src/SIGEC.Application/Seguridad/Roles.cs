namespace SIGEC.Application.Seguridad;
public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Auditor = "Auditor";
    public const string Responsable = "ResponsableEmpresarial";
    public static readonly string[] Todos = { Administrador, Auditor, Responsable };
    public static bool EsOperativo(string? rol) => rol == Auditor || rol == Responsable;
    public static string Etiqueta(string? rol) => rol == Responsable ? "Responsable empresarial" : rol ?? "Sin rol";
}
