using Bmg.Proposta.Application.Responses;
using MediatR;

namespace Bmg.Proposta.Application.UseCases.V1.CriarProposta;

public class CriarPropostaCommand : IRequest<PropostaResponse>
{
    public string NomeSegurado { get; set; } = string.Empty;
    public string CpfSegurado { get; set; } = string.Empty;
    public decimal ValorSeguro { get; set; }
    public string TipoSeguro { get; set; } = string.Empty;
}