using Microsoft.EntityFrameworkCore;
using SIGEC.Domain;

namespace SIGEC.Infrastructure;
public sealed class SigecDbContext(DbContextOptions<SigecDbContext> options) : DbContext(options)
{
    public DbSet<Empresa> Empresas => Set<Empresa>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var empresa = modelBuilder.Entity<Empresa>();
        empresa.ToTable("Empresas");
        empresa.HasKey(x => x.Id);
        empresa.Property(x => x.Nombre).HasMaxLength(200).IsRequired();
        empresa.Property(x => x.Sector).HasMaxLength(100).IsRequired();
        empresa.Property(x => x.Actividad).HasMaxLength(500).IsRequired();
        empresa.Property(x => x.FechaRegistroUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
    }
}
