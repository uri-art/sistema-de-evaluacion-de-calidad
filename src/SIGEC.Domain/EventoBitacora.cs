namespace SIGEC.Domain;
public sealed class EventoBitacora
{
    public long Id { get; set; }
    public DateTime FechaUtc { get; set; } = DateTime.UtcNow;
    public string Accion { get; set; } = "";
    public string? UsuarioId { get; set; }
    public string? ObjetivoId { get; set; }
    public string Resultado { get; set; } = "";
}
