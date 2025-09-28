using Bmg.Proposta.Application.Responses;
using MediatR;

namespace Bmg.Proposta.Application.UseCases.V1.ObterProposta;

public class ObterPropostaQuery(Guid id) : IRequest<PropostaResponse?>
{
    public Guid Id { get; set; } = id;
}