using Bmg.Proposta.Domain.Interfaces;
using Bmg.Proposta.Infra.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Bmg.Proposta.Infra.Config.Extensions;

public static class Repositories
{
    public static IServiceCollection AdicionarRepositories(this IServiceCollection services)
    {
        services.AddScoped<IPropostaRepository, PropostaRepository>();

        return services;
    }
}