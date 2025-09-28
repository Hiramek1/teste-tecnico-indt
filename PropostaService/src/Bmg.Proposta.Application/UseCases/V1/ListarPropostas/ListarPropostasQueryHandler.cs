using Bmg.Proposta.Application.Responses;
using Bmg.Proposta.Domain.Entities;
using Bmg.Proposta.Domain.Enums;
using Bmg.Proposta.Domain.Interfaces;
using MediatR;

namespace Bmg.Proposta.Application.UseCases.V1.ListarPropostas;

public class ListarPropostasQueryHandler(IPropostaRepository propostaRepository) : IRequestHandler<ListarPropostasQuery, IEnumerable<PropostaResponse>>
{

    public async Task<IEnumerable<PropostaResponse>> Handle(ListarPropostasQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<PropostaEntity> propostas;

        if (request.Status.HasValue)
        {
            if (Enum.IsDefined(typeof(StatusProposta), request.Status.Value))
            {
                var status = (StatusProposta)request.Status.Value;
                propostas = await propostaRepository.ObterPorStatusAsync(status, cancellationToken);
            }
            else
            {
                throw new ArgumentException($"Status inválido: {request.Status}. Valores aceitos: 1 (EmAnalise), 2 (Aprovada), 3 (Rejeitada)");
            }
        }
        else if (!string.IsNullOrWhiteSpace(request.CpfSegurado))
        {
            propostas = await propostaRepository.ObterPorCpfAsync(request.CpfSegurado, cancellationToken);
        }
        else
        {
            propostas = await propostaRepository.ObterTodosAsync(cancellationToken);
        }

        return propostas.Select(p => new PropostaResponse
        {
            Id = p.Id,
            NomeSegurado = p.NomeSegurado,
            CpfSegurado = p.CpfSegurado,
            ValorSeguro = p.ValorSeguro,
            TipoSeguro = p.TipoSeguro.ToString(),
            Status = ((int)p.Status).ToString(),
            DataCriacao = p.DataCriacao,
            DataAtualizacao = p.DataAtualizacao
        });
    }
}