using Bmg.Contratacao.Application.Responses;
using Bmg.Contratacao.Domain.Entities;
using Bmg.Contratacao.Domain.Interfaces;
using MediatR;

namespace Bmg.Contratacao.Application.UseCases.V1.ObterContratacao;

public class ObterContratacaoQueryHandler(IContratacaoRepository contratacaoRepository) : IRequestHandler<ObterContratacaoQuery, ContratacaoResponse?>
{

    public async Task<ContratacaoResponse?> Handle(ObterContratacaoQuery request, CancellationToken cancellationToken)
    {
        var contratacao = await contratacaoRepository.ObterPorIdAsync(request.Id, cancellationToken);

        if (contratacao == null)
            return null;

        contratacao.VerificarVencimento();

        return new ContratacaoResponse
        {
            Id = contratacao.Id,
            PropostaId = contratacao.PropostaId,
            NumeroContrato = contratacao.NumeroContrato,
            DataContratacao = contratacao.DataContratacao,
            ValorPremio = contratacao.ValorPremio,
            StatusContrato = contratacao.StatusContrato.ToString(),
            DataInicioVigencia = contratacao.DataInicioVigencia,
            DataFimVigencia = contratacao.DataFimVigencia,
            DataCriacao = contratacao.DataCriacao,
            DataAtualizacao = contratacao.DataAtualizacao,
            EstaVigente = contratacao.EstaVigente(),
            EstaVencido = contratacao.EstaVencido()
        };
    }
}