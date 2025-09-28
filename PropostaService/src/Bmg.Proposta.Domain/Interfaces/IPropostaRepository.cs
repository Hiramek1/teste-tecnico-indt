using Bmg.Proposta.Domain.Entities;
using Bmg.Proposta.Domain.Enums;

namespace Bmg.Proposta.Domain.Interfaces;

public interface IPropostaRepository
{
    Task<PropostaEntity?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<PropostaEntity>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<PropostaEntity>> ObterPorStatusAsync(StatusProposta status, CancellationToken cancellationToken = default);
    Task<IEnumerable<PropostaEntity>> ObterPorCpfAsync(string cpf, CancellationToken cancellationToken = default);
    Task<PropostaEntity> AdicionarAsync(PropostaEntity proposta, CancellationToken cancellationToken = default);
    Task AtualizarAsync(PropostaEntity proposta, CancellationToken cancellationToken = default);
    Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default);
}