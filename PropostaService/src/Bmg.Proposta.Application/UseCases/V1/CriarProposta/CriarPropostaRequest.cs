namespace Bmg.Proposta.Application.UseCases.V1.CriarProposta;

public class CriarPropostaRequest
{
    public string NomeSegurado { get; set; } = string.Empty;
    public string CpfSegurado { get; set; } = string.Empty;
    public decimal ValorSeguro { get; set; }
    public string TipoSeguro { get; set; } = string.Empty;
}