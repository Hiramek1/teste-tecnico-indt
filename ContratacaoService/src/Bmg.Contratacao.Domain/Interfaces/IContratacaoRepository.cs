using Bmg.Contratacao.Domain.Entities;
using Bmg.Contratacao.Domain.Enums;

namespace Bmg.Contratacao.Domain.Interfaces;

public interface IContratacaoRepository
{
    Task<ContratacaoEntity?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ContratacaoEntity?> ObterPorNumeroContratoAsync(string numeroContrato, CancellationToken cancellationToken = default);
    Task<IEnumerable<ContratacaoEntity>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ContratacaoEntity>> ObterPorStatusAsync(StatusContrato status, CancellationToken cancellationToken = default);
    Task<IEnumerable<ContratacaoEntity>> ObterPorPropostaIdAsync(Guid propostaId, CancellationToken cancellationToken = default);
    Task<ContratacaoEntity> AdicionarAsync(ContratacaoEntity contratacao, CancellationToken cancellationToken = default);
    Task AtualizarAsync(ContratacaoEntity contratacao, CancellationToken cancellationToken = default);
    Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExisteContratacaoParaPropostaAsync(Guid propostaId, CancellationToken cancellationToken = default);
}