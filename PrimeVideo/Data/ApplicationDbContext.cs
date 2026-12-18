using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Models;

namespace PrimeVideo.Data;

/// <summary>
/// Contexto independiente de PrimeVideoContext. Gestiona ASP.NET Core Identity
/// y la entidad Favorito (migración Code First).
/// </summary>
public sealed class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Favorito> Favoritos => Set<Favorito>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Favorito>(entity =>
        {
            entity.ToTable("Favoritos");
            entity.HasKey(f => f.Id);

            entity.Property(f => f.UserId)
                .IsRequired()
                .HasMaxLength(450);

            entity.Property(f => f.ContenidoId)
                .IsRequired();

            entity.Property(f => f.FechaRegistro)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("now()");

            entity.HasIndex(f => new { f.UserId, f.ContenidoId }).IsUnique();

            // Relación con el usuario de Identity (FK generada por la migración).
            entity.HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
