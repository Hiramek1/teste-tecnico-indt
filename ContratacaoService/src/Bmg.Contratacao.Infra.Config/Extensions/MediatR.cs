using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Bmg.Contratacao.Infra.Config.Extensions;

public static class MediatR
{
    public static IServiceCollection AdicionarMediatR(this IServiceCollection services)
    {
        var applicationAssembly = Assembly.Load("Bmg.Contratacao.Application");

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));

        return services;
    }
}