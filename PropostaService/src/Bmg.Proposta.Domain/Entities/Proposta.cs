using Bmg.Proposta.Domain.Enums;

namespace Bmg.Proposta.Domain.Entities;

public class PropostaEntity
{
    protected PropostaEntity() { }

    public Guid Id { get; private set; }
    public string NomeSegurado { get; private set; } = string.Empty;
    public string CpfSegurado { get; private set; } = string.Empty;
    public decimal ValorSeguro { get; private set; }
    public TipoSeguro TipoSeguro { get; private set; }
    public StatusProposta Status { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime DataAtualizacao { get; private set; }

    public PropostaEntity(
        string nomeSegurado,
        string cpfSegurado,
        decimal valorSeguro,
        TipoSeguro tipoSeguro)
    {
        Id = Guid.NewGuid();
        NomeSegurado = nomeSegurado;
        CpfSegurado = LimparCpf(cpfSegurado);
        ValorSeguro = valorSeguro;
        TipoSeguro = tipoSeguro;
        Status = StatusProposta.EmAnalise;
        DataCriacao = DateTime.UtcNow;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void AlterarStatus(StatusProposta status)
    {
        if (Status == status)
            return;

        ValidarMudancaStatus(status);

        Status = status;
        DataAtualizacao = DateTime.UtcNow;
    }

    public bool PodeSerContratada()
    {
        return Status == StatusProposta.Aprovada;
    }


    private void ValidarMudancaStatus(StatusProposta status)
    {
        var mudancasValidas = new Dictionary<StatusProposta, StatusProposta[]>
        {
            { StatusProposta.EmAnalise, new[] { StatusProposta.Aprovada, StatusProposta.Rejeitada } },
            { StatusProposta.Aprovada, Array.Empty<StatusProposta>() },
            { StatusProposta.Rejeitada, Array.Empty<StatusProposta>() }
        };

        if (!mudancasValidas[Status].Contains(status))
            throw new InvalidOperationException($"Não é possível alterar status de {Status} para {status}");
    }

    private static string LimparCpf(string cpf)
    {
        return cpf.Replace(".", "").Replace("-", "").Trim();
    }
}