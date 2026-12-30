using FiapConexaoSolidaria.Campaigns.Dominio;
using Microsoft.EntityFrameworkCore;

namespace FiapConexaoSolidaria.Campaigns.Dados;

public sealed class CampanhasDbContext(DbContextOptions<CampanhasDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Campanha> Campanhas => Set<Campanha>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(usuario =>
        {
            usuario.ToTable("usuarios");
            usuario.Property(u => u.NomeCompleto).HasMaxLength(150);
            usuario.Property(u => u.Email).HasMaxLength(256);
            usuario.HasIndex(u => u.Email).IsUnique();
            usuario.Property(u => u.Cpf).HasMaxLength(11).IsFixedLength();
            usuario.Property(u => u.SenhaHash).HasMaxLength(100);
            usuario.Property(u => u.Perfil).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Campanha>(campanha =>
        {
            campanha.ToTable("campanhas");
            campanha.Property(c => c.Titulo).HasMaxLength(150);
            campanha.Property(c => c.Descricao).HasMaxLength(2000);
            campanha.Property(c => c.MetaFinanceira).HasPrecision(18, 2);
            campanha.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
            campanha.HasIndex(c => c.Status);
        });
    }
}
