using Bmg.Proposta.Domain.Enums;
using MediatR;

namespace Bmg.Proposta.Application.UseCases.V1.AlterarStatusProposta;

public class AlterarStatusPropostaCommand : IRequest<bool>
{
    public Guid PropostaId { get; set; }
    public StatusProposta NovoStatus { get; set; }
}