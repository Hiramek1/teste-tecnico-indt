using Bmg.Proposta.Application.Responses;
using MediatR;

namespace Bmg.Proposta.Application.UseCases.V1.ListarPropostas;

public class ListarPropostasQuery : IRequest<IEnumerable<PropostaResponse>>
{
    public int? Status { get; set; }
    public string CpfSegurado { get; set; } = string.Empty;
}