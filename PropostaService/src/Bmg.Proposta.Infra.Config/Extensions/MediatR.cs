using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Bmg.Proposta.Infra.Config.Extensions;

public static class MediatR
{
    public static IServiceCollection AdicionarMediatR(this IServiceCollection services)
    {
        var applicationAssembly = Assembly.Load("Bmg.Proposta.Application");

        services.AddMediatR(c => c.RegisterServicesFromAssembly(applicationAssembly));

        return services;
    }
}