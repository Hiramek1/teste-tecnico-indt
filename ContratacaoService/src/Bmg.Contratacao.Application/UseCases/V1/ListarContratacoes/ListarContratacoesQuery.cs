using Bmg.Contratacao.Application.Responses;
using MediatR;

namespace Bmg.Contratacao.Application.UseCases.V1.ListarContratacoes;

public class ListarContratacoesQuery : IRequest<IEnumerable<ContratacaoResponse>>
{
    public int? Status { get; set; }
    public Guid? PropostaId { get; set; }
}