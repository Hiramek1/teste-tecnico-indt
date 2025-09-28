namespace Bmg.Contratacao.Application.Responses;

public class ContratacaoResponse
{
    public Guid Id { get; set; }
    public Guid PropostaId { get; set; }
    public string NumeroContrato { get; set; } = string.Empty;
    public DateTime DataContratacao { get; set; }
    public decimal ValorPremio { get; set; }
    public string StatusContrato { get; set; } = string.Empty;
    public DateTime DataInicioVigencia { get; set; }
    public DateTime DataFimVigencia { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime DataAtualizacao { get; set; }
    public bool EstaVigente { get; set; }
    public bool EstaVencido { get; set; }
}