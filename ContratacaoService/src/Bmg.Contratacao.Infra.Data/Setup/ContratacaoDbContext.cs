using Bmg.Contratacao.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bmg.Contratacao.Infra.Data.Setup;

public class ContratacaoDbContext(DbContextOptions<ContratacaoDbContext> options) : DbContext(options)
{

    public DbSet<ContratacaoEntity> Contratacoes { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ContratacaoEntity>(entity =>
        {
            entity.ToTable("contratacoes");

            entity.HasKey(c => c.Id);

            entity.Property(c => c.Id)
                .HasColumnName("id")
                .IsRequired();

            entity.Property(c => c.PropostaId)
                .HasColumnName("proposta_id")
                .IsRequired();

            entity.Property(c => c.NumeroContrato)
                .HasColumnName("numero_contrato")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(c => c.DataContratacao)
                .HasColumnName("data_contratacao")
                .IsRequired();

            entity.Property(c => c.ValorPremio)
                .HasColumnName("valor_premio")
                .HasColumnType("decimal(15,2)")
                .IsRequired();

            entity.Property(c => c.StatusContrato)
                .HasColumnName("status_contrato")
                .HasMaxLength(20)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(c => c.DataInicioVigencia)
                .HasColumnName("data_inicio_vigencia")
                .IsRequired();

            entity.Property(c => c.DataFimVigencia)
                .HasColumnName("data_fim_vigencia")
                .IsRequired();

            entity.Property(c => c.DataCriacao)
                .HasColumnName("data_criacao")
                .IsRequired();

            entity.Property(c => c.DataAtualizacao)
                .HasColumnName("data_atualizacao")
                .IsRequired();

            entity.HasIndex(c => c.PropostaId)
                .HasDatabaseName("idx_contratacoes_proposta_id");

            entity.HasIndex(c => c.NumeroContrato)
                .IsUnique()
                .HasDatabaseName("idx_contratacoes_numero_contrato");

            entity.HasIndex(c => c.StatusContrato)
                .HasDatabaseName("idx_contratacoes_status");
        });

    }
}