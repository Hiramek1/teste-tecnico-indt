using Bmg.Proposta.Infra.Data.Setup.Api;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bmg.Proposta.Infra.Config.Extensions;

public static class HttpClients
{
    public static IServiceCollection AdicionarHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        // Register HttpClientWrapper for future integrations
        services.AddHttpClient<IHttpClientWrapper, HttpClientWrapper>((serviceProvider, client) =>
        {
            client.DefaultRequestHeaders.Add("User-Agent", "PropostaService/1.0");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        return services;
    }
}