namespace Bmg.Contratacao.Domain.Interfaces;

public interface IPropostaServiceClient
{
    Task<PropostaDto?> ObterPropostaPorIdAsync(Guid propostaId, CancellationToken cancellationToken = default);
    Task<bool> PropostaEstaAprovadaAsync(Guid propostaId, CancellationToken cancellationToken = default);
}

public class PropostaDto
{
    public Guid Id { get; set; }
    public string NomeSegurado { get; set; } = string.Empty;
    public string CpfSegurado { get; set; } = string.Empty;
    public decimal ValorSeguro { get; set; }
    public string TipoSeguro { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public DateTime DataAtualizacao { get; set; }
}