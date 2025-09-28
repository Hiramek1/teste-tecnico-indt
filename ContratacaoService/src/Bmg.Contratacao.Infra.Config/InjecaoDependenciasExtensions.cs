using Bmg.Contratacao.Infra.Config.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bmg.Contratacao.Infra.Config;

public static class InjecaoDependenciasExtensions
{
    public static IServiceCollection RegistrarDependencias(this IServiceCollection services, IConfiguration configuration)
    {
        services.AdicionarDatabase(configuration);
        services.AdicionarRepositories();
        services.AdicionarMediatR();
        services.AdicionarHttpClients(configuration);
        services.AdicionarSwagger();

        return services;
    }
}