using Bmg.Contratacao.Domain.Interfaces;
using Bmg.Contratacao.Infra.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Bmg.Contratacao.Infra.Config.Extensions;

public static class Repositories
{
    public static IServiceCollection AdicionarRepositories(this IServiceCollection services)
    {
        services.AddScoped<IContratacaoRepository, ContratacaoRepository>();

        return services;
    }
}