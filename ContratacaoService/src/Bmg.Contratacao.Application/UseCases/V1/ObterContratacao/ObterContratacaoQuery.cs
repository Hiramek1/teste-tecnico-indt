using Bmg.Contratacao.Application.Responses;
using MediatR;

namespace Bmg.Contratacao.Application.UseCases.V1.ObterContratacao;

public class ObterContratacaoQuery : IRequest<ContratacaoResponse?>
{
    public Guid Id { get; set; }

    public ObterContratacaoQuery(Guid id)
    {
        Id = id;
    }
}