namespace SIGEC.Web.Models;

public sealed record ModuleInfo(string Key, string Title, string Icon, string Group, string Description, string[] Features, string Phase);

public static class ModuleCatalog
{
    public static IReadOnlyList<ModuleInfo> All { get; } = new ModuleInfo[]
    {
        new("empresas", "Empresas", "building", "Organizaciones", "Registra y administra los perfiles de las organizaciones.", new[] { "Registro empresarial", "Perfiles y sectores", "Certificaciones" }, "03"),
        new("normas", "Normas y leyes", "book", "Cumplimiento", "Consulta el catálogo de referencias normativas y sus versiones.", new[] { "Catálogo normativo", "Categorías y ediciones", "Fuentes oficiales" }, "04"),
        new("diagnostico", "Diagnóstico", "scan", "Cumplimiento", "Determina qué normas corresponden a las características de cada organización.", new[] { "Perfil y alcance", "Reglas de aplicabilidad", "Confirmación del auditor" }, "06"),
        new("auditorias", "Auditorías", "clipboard", "Cumplimiento", "Planifica, ejecuta y consulta las evaluaciones de cumplimiento.", new[] { "Planificación", "Cuestionarios", "Historial de auditorías" }, "07"),
        new("evidencias", "Evidencias", "folder", "Cumplimiento", "Organiza los documentos y pruebas que respaldan las evaluaciones.", new[] { "Documentos", "Pruebas técnicas", "Revisión de evidencias" }, "08"),
        new("resultados", "Resultados", "chart", "Seguimiento", "Analiza los indicadores de calidad, cumplimiento y riesgos.", new[] { "Indicadores", "Cumplimiento por categoría", "Evolución histórica" }, "10"),
        new("mejora", "Plan de mejora", "target", "Seguimiento", "Gestiona hallazgos, responsables y acciones correctivas.", new[] { "Hallazgos", "Acciones correctivas", "Reevaluación" }, "11"),
        new("reportes", "Reportes", "file", "Seguimiento", "Consulta y exporta informes de auditoría y matrices de evaluación.", new[] { "Informes PDF", "Matrices Excel", "Comparativas" }, "12"),
        new("configuracion", "Configuración", "settings", "Administración", "Administra las preferencias, usuarios y mantenimiento del sistema.", new[] { "Usuarios y roles", "Configuración", "Bitácora y respaldo" }, "02"),
    };

    public static ModuleInfo? Find(string? key) =>
        All.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.OrdinalIgnoreCase));
}
