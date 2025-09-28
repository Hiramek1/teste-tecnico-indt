using Bmg.Contratacao.Application.Responses;
using MediatR;

namespace Bmg.Contratacao.Application.UseCases.V1.CriarContratacao;

public class CriarContratacaoCommand : IRequest<ContratacaoResponse>
{
    public Guid PropostaId { get; set; }
    public decimal ValorPremio { get; set; }
    public DateTime DataInicioVigencia { get; set; }
    public DateTime DataFimVigencia { get; set; }
}