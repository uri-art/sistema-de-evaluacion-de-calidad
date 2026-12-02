namespace SIGEC.Application;
public interface IConexionDiagnostico
{
    Task<bool> VerificarAsync(CancellationToken cancellationToken = default);
}
