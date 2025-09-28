namespace Bmg.Contratacao.Application.UseCases.V1.CriarContratacao;

public class CriarContratacaoRequest
{
    public Guid PropostaId { get; set; }
    public decimal ValorPremio { get; set; }
    public DateTime DataInicioVigencia { get; set; }
    public DateTime DataFimVigencia { get; set; }
}