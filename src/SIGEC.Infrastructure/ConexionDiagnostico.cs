using SIGEC.Application;
namespace SIGEC.Infrastructure;
public sealed class ConexionDiagnostico(SigecDbContext db) : IConexionDiagnostico
{
    public Task<bool> VerificarAsync(CancellationToken cancellationToken = default) =>
        db.Database.CanConnectAsync(cancellationToken);
}
