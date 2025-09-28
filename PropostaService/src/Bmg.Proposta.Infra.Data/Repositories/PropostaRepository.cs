using Bmg.Proposta.Domain.Entities;
using Bmg.Proposta.Domain.Enums;
using Bmg.Proposta.Domain.Interfaces;
using Bmg.Proposta.Infra.Data.Setup;
using Microsoft.EntityFrameworkCore;

namespace Bmg.Proposta.Infra.Data.Repositories;

public class PropostaRepository(PropostaDbContext context) : IPropostaRepository
{

    public async Task<PropostaEntity?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Propostas
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<PropostaEntity>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        return await context.Propostas
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PropostaEntity>> ObterPorStatusAsync(StatusProposta status, CancellationToken cancellationToken = default)
    {
        return await context.Propostas
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PropostaEntity>> ObterPorCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        var cpfLimpo = cpf.Replace(".", "").Replace("-", "").Trim();

        return await context.Propostas
            .Where(p => p.CpfSegurado == cpfLimpo)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<PropostaEntity> AdicionarAsync(PropostaEntity proposta, CancellationToken cancellationToken = default)
    {
        context.Propostas.Add(proposta);
        await context.SaveChangesAsync(cancellationToken);
        return proposta;
    }

    public async Task AtualizarAsync(PropostaEntity proposta, CancellationToken cancellationToken = default)
    {
        context.Propostas.Update(proposta);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Propostas
            .AnyAsync(p => p.Id == id, cancellationToken);
    }
}