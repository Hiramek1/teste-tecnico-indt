using Bmg.Proposta.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bmg.Proposta.Infra.Data.Setup;

public class PropostaDbContext(DbContextOptions<PropostaDbContext> options) : DbContext(options)
{

    public DbSet<PropostaEntity> Propostas { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PropostaEntity>(entity =>
        {
            entity.ToTable("propostas");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id)
                .HasColumnName("id")
                .IsRequired();

            entity.Property(p => p.NomeSegurado)
                .HasColumnName("nome_segurado")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(p => p.CpfSegurado)
                .HasColumnName("cpf_segurado")
                .HasMaxLength(11)
                .IsRequired();

            entity.Property(p => p.ValorSeguro)
                .HasColumnName("valor_seguro")
                .HasColumnType("decimal(15,2)")
                .IsRequired();

            entity.Property(p => p.TipoSeguro)
                .HasColumnName("tipo_seguro")
                .HasMaxLength(100)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(p => p.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(p => p.DataCriacao)
                .HasColumnName("data_criacao")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.Property(p => p.DataAtualizacao)
                .HasColumnName("data_atualizacao")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.HasIndex(p => p.CpfSegurado)
                .HasDatabaseName("idx_propostas_cpf");

            entity.HasIndex(p => p.Status)
                .HasDatabaseName("idx_propostas_status");
        });

    }
}