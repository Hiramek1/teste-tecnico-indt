using Bmg.Proposta.Application.Responses;
using Bmg.Proposta.Domain.Interfaces;
using MediatR;

namespace Bmg.Proposta.Application.UseCases.V1.ObterProposta;

public class ObterPropostaQueryHandler(IPropostaRepository propostaRepository) : IRequestHandler<ObterPropostaQuery, PropostaResponse?>
{

    public async Task<PropostaResponse?> Handle(ObterPropostaQuery request, CancellationToken cancellationToken)
    {
        var proposta = await propostaRepository.ObterPorIdAsync(request.Id, cancellationToken);

        if (proposta == null)
            return null;

        return new PropostaResponse
        {
            Id = proposta.Id,
            NomeSegurado = proposta.NomeSegurado,
            CpfSegurado = proposta.CpfSegurado,
            ValorSeguro = proposta.ValorSeguro,
            TipoSeguro = proposta.TipoSeguro.ToString(),
            Status = proposta.Status.ToString(),
            DataCriacao = proposta.DataCriacao,
            DataAtualizacao = proposta.DataAtualizacao
        };
    }
}