using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SIGEC.Domain;

namespace SIGEC.Infrastructure.Seguridad;
public sealed class SeguridadDbContext(DbContextOptions<SeguridadDbContext> options)
    : IdentityDbContext<UsuarioSigec, IdentityRole, string>(options)
{
    public DbSet<EventoBitacora> Bitacora => Set<EventoBitacora>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<UsuarioSigec>(e => {
            e.Property(x => x.Id).HasMaxLength(128);
            e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
        });
        b.Entity<IdentityRole>().Property(x => x.Id).HasMaxLength(128);
        b.Entity<IdentityUserRole<string>>(e => {
            e.Property(x => x.UserId).HasMaxLength(128);
            e.Property(x => x.RoleId).HasMaxLength(128);
        });
        b.Entity<IdentityUserClaim<string>>().Property(x => x.UserId).HasMaxLength(128);
        b.Entity<IdentityRoleClaim<string>>().Property(x => x.RoleId).HasMaxLength(128);
        b.Entity<IdentityUserLogin<string>>(e => {
            e.Property(x => x.UserId).HasMaxLength(128);
            e.Property(x => x.LoginProvider).HasMaxLength(128);
            e.Property(x => x.ProviderKey).HasMaxLength(128);
        });
        b.Entity<IdentityUserToken<string>>(e => {
            e.Property(x => x.UserId).HasMaxLength(128);
            e.Property(x => x.LoginProvider).HasMaxLength(128);
            e.Property(x => x.Name).HasMaxLength(128);
        });
        b.Entity<EventoBitacora>(e => {
            e.ToTable("Bitacora");
            e.HasKey(x => x.Id);
            e.Property(x => x.FechaUtc).HasColumnType("datetime2");
            e.Property(x => x.Accion).HasMaxLength(80).IsRequired();
            e.Property(x => x.Resultado).HasMaxLength(40).IsRequired();
            e.Property(x => x.UsuarioId).HasMaxLength(128);
            e.Property(x => x.ObjetivoId).HasMaxLength(128);
            e.HasIndex(x => x.FechaUtc);
        });
    }
}
