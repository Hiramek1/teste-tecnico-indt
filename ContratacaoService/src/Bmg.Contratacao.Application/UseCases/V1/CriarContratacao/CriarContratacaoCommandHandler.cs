using Bmg.Contratacao.Application.Responses;
using Bmg.Contratacao.Domain.Entities;
using Bmg.Contratacao.Domain.Interfaces;
using MediatR;

namespace Bmg.Contratacao.Application.UseCases.V1.CriarContratacao;

public class CriarContratacaoCommandHandler(
    IContratacaoRepository contratacaoRepository,
    IPropostaServiceClient propostaServiceClient) : IRequestHandler<CriarContratacaoCommand, ContratacaoResponse>
{

    public async Task<ContratacaoResponse> Handle(CriarContratacaoCommand request, CancellationToken cancellationToken)
    {
        var propostaAprovada = await propostaServiceClient.PropostaEstaAprovadaAsync(request.PropostaId, cancellationToken);

        if (!propostaAprovada)
            throw new InvalidOperationException("Apenas propostas aprovadas podem ser contratadas");

        var contratacaoExistente = await contratacaoRepository.ExisteContratacaoParaPropostaAsync(request.PropostaId, cancellationToken);

        if (contratacaoExistente)
            throw new InvalidOperationException("Já existe uma contratação para esta proposta");

        var contratacao = new ContratacaoEntity(
            request.PropostaId,
            request.ValorPremio,
            request.DataInicioVigencia,
            request.DataFimVigencia);

        await contratacaoRepository.AdicionarAsync(contratacao, cancellationToken);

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