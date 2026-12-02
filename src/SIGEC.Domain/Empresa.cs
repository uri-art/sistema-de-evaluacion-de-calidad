namespace SIGEC.Domain;
public sealed class Empresa
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public string Actividad { get; set; } = string.Empty;
    public DateTime FechaRegistroUtc { get; set; } = DateTime.UtcNow;
}
