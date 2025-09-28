using Bmg.Contratacao.Domain.Interfaces;
using Bmg.Contratacao.Infra.Config.Services;
using Bmg.Contratacao.Infra.Data.Setup.Api;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bmg.Contratacao.Infra.Config.Extensions;

public static class HttpClients
{
    public static IServiceCollection AdicionarHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PropostaServiceOptions>(
            configuration.GetSection(PropostaServiceOptions.SectionName));

        services.AddHttpClient<IHttpClientWrapper, HttpClientWrapper>((serviceProvider, client) =>
        {
            var options = configuration.GetSection(PropostaServiceOptions.SectionName).Get<PropostaServiceOptions>();
            if (options?.BaseUrl != null)
            {
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            }

            client.DefaultRequestHeaders.Add("User-Agent", "ContratacaoService/1.0");
        });

        services.AddScoped<IPropostaServiceClient, PropostaServiceClient>();

        return services;
    }
}