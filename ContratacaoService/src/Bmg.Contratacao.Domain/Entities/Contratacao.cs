using Bmg.Contratacao.Domain.Enums;

namespace Bmg.Contratacao.Domain.Entities;

public class ContratacaoEntity
{
    protected ContratacaoEntity() { }

    public Guid Id { get; private set; }
    public Guid PropostaId { get; private set; }
    public string NumeroContrato { get; private set; } = string.Empty;
    public DateTime DataContratacao { get; private set; }
    public decimal ValorPremio { get; private set; }
    public StatusContrato StatusContrato { get; private set; }
    public DateTime DataInicioVigencia { get; private set; }
    public DateTime DataFimVigencia { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime DataAtualizacao { get; private set; }

    public ContratacaoEntity(
        Guid propostaId,
        decimal valorPremio,
        DateTime dataInicioVigencia,
        DateTime dataFimVigencia)
    {
        Id = Guid.NewGuid();
        PropostaId = propostaId;
        NumeroContrato = GerarNumeroContrato();
        DataContratacao = DateTime.UtcNow;
        ValorPremio = valorPremio;
        StatusContrato = StatusContrato.Ativo;
        DataInicioVigencia = dataInicioVigencia;
        DataFimVigencia = dataFimVigencia;
        DataCriacao = DateTime.UtcNow;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void AlterarStatus(StatusContrato novoStatus)
    {
        if (StatusContrato == novoStatus)
            return;

        ValidarMudancaStatus(novoStatus);

        StatusContrato = novoStatus;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void CancelarContrato()
    {
        if (StatusContrato == StatusContrato.Cancelado)
            throw new InvalidOperationException("Contrato já está cancelado");

        if (StatusContrato == StatusContrato.Vencido)
            throw new InvalidOperationException("Não é possível cancelar um contrato vencido");

        StatusContrato = StatusContrato.Cancelado;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void SuspenderContrato()
    {
        if (StatusContrato != StatusContrato.Ativo)
            throw new InvalidOperationException("Apenas contratos ativos podem ser suspensos");

        StatusContrato = StatusContrato.Suspenso;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void ReativarContrato()
    {
        if (StatusContrato != StatusContrato.Suspenso)
            throw new InvalidOperationException("Apenas contratos suspensos podem ser reativados");

        if (DateTime.UtcNow > DataFimVigencia)
            throw new InvalidOperationException("Não é possível reativar um contrato com vigência expirada");

        StatusContrato = StatusContrato.Ativo;
        DataAtualizacao = DateTime.UtcNow;
    }

    public bool EstaVigente()
    {
        var hoje = DateTime.UtcNow.Date;
        return StatusContrato == StatusContrato.Ativo &&
               hoje >= DataInicioVigencia.Date &&
               hoje <= DataFimVigencia.Date;
    }

    public bool EstaVencido()
    {
        return DateTime.UtcNow.Date > DataFimVigencia.Date;
    }

    public void VerificarVencimento()
    {
        if (EstaVencido() && StatusContrato == StatusContrato.Ativo)
        {
            StatusContrato = StatusContrato.Vencido;
            DataAtualizacao = DateTime.UtcNow;
        }
    }


    private void ValidarMudancaStatus(StatusContrato novoStatus)
    {
        var mudancasValidas = new Dictionary<StatusContrato, StatusContrato[]>
        {
            { StatusContrato.Ativo, new[] { StatusContrato.Cancelado, StatusContrato.Suspenso, StatusContrato.Vencido } },
            { StatusContrato.Suspenso, new[] { StatusContrato.Ativo, StatusContrato.Cancelado, StatusContrato.Vencido } },
            { StatusContrato.Cancelado, Array.Empty<StatusContrato>() },
            { StatusContrato.Vencido, Array.Empty<StatusContrato>() }
        };

        if (!mudancasValidas[StatusContrato].Contains(novoStatus))
            throw new InvalidOperationException($"Não é possível alterar status de {StatusContrato} para {novoStatus}");
    }

    private static string GerarNumeroContrato()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var random = new Random().Next(1000, 9999);
        return $"BMG{timestamp}{random}";
    }
}