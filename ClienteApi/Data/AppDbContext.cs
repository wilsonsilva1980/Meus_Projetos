using ClienteApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClienteApi.Data;

/// <summary>
/// Database context for the Cliente API application
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// DbSet for managing Cliente entities
    /// </summary>
    public DbSet<Cliente> Clientes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            // Table name
            entity.ToTable("Clientes");

            // Primary key
            entity.HasKey(c => c.Id);

            // Id configuration
            entity.Property(c => c.Id)
                .ValueGeneratedOnAdd();

            // Nome configuration
            entity.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(100);

            // CPF configuration - Unique index
            entity.Property(c => c.Cpf)
                .IsRequired()
                .HasMaxLength(14);
            entity.HasIndex(c => c.Cpf)
                .IsUnique()
                .HasDatabaseName("IX_Clientes_Cpf");

            // RG configuration
            entity.Property(c => c.Rg)
                .HasMaxLength(12);

            // CodigoCliente configuration - Unique index
            entity.Property(c => c.CodigoCliente)
                .IsRequired()
                .HasMaxLength(20);
            entity.HasIndex(c => c.CodigoCliente)
                .IsUnique()
                .HasDatabaseName("IX_Clientes_CodigoCliente");

            // Email configuration - Unique index
            entity.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(150);
            entity.HasIndex(c => c.Email)
                .IsUnique()
                .HasDatabaseName("IX_Clientes_Email");

            // DataCadastro configuration
            entity.Property(c => c.DataCadastro)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            // DataAtualizacao configuration
            entity.Property(c => c.DataAtualizacao);

            // Ativo configuration
            entity.Property(c => c.Ativo)
                .IsRequired()
                .HasDefaultValue(true);
        });
    }
}
