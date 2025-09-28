using Bmg.Contratacao.Application.Responses;
using Bmg.Contratacao.Domain.Entities;
using Bmg.Contratacao.Domain.Enums;
using Bmg.Contratacao.Domain.Interfaces;
using MediatR;

namespace Bmg.Contratacao.Application.UseCases.V1.ListarContratacoes;

public class ListarContratacoesQueryHandler(IContratacaoRepository contratacaoRepository) : IRequestHandler<ListarContratacoesQuery, IEnumerable<ContratacaoResponse>>
{

    public async Task<IEnumerable<ContratacaoResponse>> Handle(ListarContratacoesQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<ContratacaoEntity> contratacoes;

        if (request.Status.HasValue)
        {
            if (Enum.IsDefined(typeof(StatusContrato), request.Status.Value))
            {
                var status = (StatusContrato)request.Status.Value;
                contratacoes = await contratacaoRepository.ObterPorStatusAsync(status, cancellationToken);
            }
            else
            {
                throw new ArgumentException($"Status inválido: {request.Status}. Valores aceitos: 1 (Ativo), 2 (Cancelado), 3 (Suspenso), 4 (Vencido)");
            }
        }
        else if (request.PropostaId.HasValue)
        {
            contratacoes = await contratacaoRepository.ObterPorPropostaIdAsync(request.PropostaId.Value, cancellationToken);
        }
        else
        {
            contratacoes = await contratacaoRepository.ObterTodosAsync(cancellationToken);
        }

        return contratacoes.Select(c => new ContratacaoResponse
        {
            Id = c.Id,
            PropostaId = c.PropostaId,
            NumeroContrato = c.NumeroContrato,
            DataContratacao = c.DataContratacao,
            ValorPremio = c.ValorPremio,
            StatusContrato = ((int)c.StatusContrato).ToString(),
            DataInicioVigencia = c.DataInicioVigencia,
            DataFimVigencia = c.DataFimVigencia,
            DataCriacao = c.DataCriacao,
            DataAtualizacao = c.DataAtualizacao,
            EstaVigente = c.EstaVigente(),
            EstaVencido = c.EstaVencido()
        });
    }
}