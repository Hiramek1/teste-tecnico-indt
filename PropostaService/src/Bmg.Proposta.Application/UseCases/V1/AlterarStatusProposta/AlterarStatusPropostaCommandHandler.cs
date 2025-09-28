using Bmg.Proposta.Domain.Enums;
using Bmg.Proposta.Domain.Interfaces;
using MediatR;

namespace Bmg.Proposta.Application.UseCases.V1.AlterarStatusProposta;

public class AlterarStatusPropostaCommandHandler(IPropostaRepository propostaRepository) : IRequestHandler<AlterarStatusPropostaCommand, bool>
{

    public async Task<bool> Handle(AlterarStatusPropostaCommand request, CancellationToken cancellationToken)
    {
        var proposta = await propostaRepository.ObterPorIdAsync(request.PropostaId, cancellationToken);

        if (proposta == null)
            return false;

        proposta.AlterarStatus(request.NovoStatus);
        await propostaRepository.AtualizarAsync(proposta, cancellationToken);

        return true;
    }
}