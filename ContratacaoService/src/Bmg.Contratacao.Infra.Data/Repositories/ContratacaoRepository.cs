using Bmg.Contratacao.Domain.Entities;
using Bmg.Contratacao.Domain.Enums;
using Bmg.Contratacao.Domain.Interfaces;
using Bmg.Contratacao.Infra.Data.Setup;
using Microsoft.EntityFrameworkCore;

namespace Bmg.Contratacao.Infra.Data.Repositories;

public class ContratacaoRepository(ContratacaoDbContext context) : IContratacaoRepository
{

    public async Task<ContratacaoEntity?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Contratacoes
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<ContratacaoEntity?> ObterPorNumeroContratoAsync(string numeroContrato, CancellationToken cancellationToken = default)
    {
        return await context.Contratacoes
            .FirstOrDefaultAsync(c => c.NumeroContrato == numeroContrato, cancellationToken);
    }

    public async Task<IEnumerable<ContratacaoEntity>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        return await context.Contratacoes
            .OrderByDescending(c => c.DataContratacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ContratacaoEntity>> ObterPorStatusAsync(StatusContrato status, CancellationToken cancellationToken = default)
    {
        return await context.Contratacoes
            .Where(c => c.StatusContrato == status)
            .OrderByDescending(c => c.DataContratacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ContratacaoEntity>> ObterPorPropostaIdAsync(Guid propostaId, CancellationToken cancellationToken = default)
    {
        return await context.Contratacoes
            .Where(c => c.PropostaId == propostaId)
            .OrderByDescending(c => c.DataContratacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<ContratacaoEntity> AdicionarAsync(ContratacaoEntity contratacao, CancellationToken cancellationToken = default)
    {
        context.Contratacoes.Add(contratacao);
        await context.SaveChangesAsync(cancellationToken);
        return contratacao;
    }

    public async Task AtualizarAsync(ContratacaoEntity contratacao, CancellationToken cancellationToken = default)
    {
        context.Contratacoes.Update(contratacao);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Contratacoes
            .AnyAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<bool> ExisteContratacaoParaPropostaAsync(Guid propostaId, CancellationToken cancellationToken = default)
    {
        return await context.Contratacoes
            .AnyAsync(c => c.PropostaId == propostaId, cancellationToken);
    }
}