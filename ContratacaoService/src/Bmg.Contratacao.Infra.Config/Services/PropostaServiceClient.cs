using Bmg.Contratacao.Domain.Interfaces;
using Bmg.Contratacao.Infra.Data.Setup.Api;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bmg.Contratacao.Infra.Config.Services;

public class PropostaServiceClient : IPropostaServiceClient
{
    private readonly IHttpClientWrapper _httpClient;
    private readonly ILogger<PropostaServiceClient> _logger;
    private readonly PropostaServiceOptions _options;

    public PropostaServiceClient(
        IHttpClientWrapper httpClient,
        IOptions<PropostaServiceOptions> options,
        ILogger<PropostaServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _options = options.Value;
    }

    public async Task<PropostaDto?> ObterPropostaPorIdAsync(Guid propostaId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _httpClient.GetAsync<PropostaDto>($"/v1/Propostas/Obter/{propostaId}", cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter proposta {PropostaId} do PropostaService", propostaId);
            throw;
        }
    }

    public async Task<bool> PropostaEstaAprovadaAsync(Guid propostaId, CancellationToken cancellationToken = default)
    {
        try
        {
            var proposta = await ObterPropostaPorIdAsync(propostaId, cancellationToken);
            return proposta?.Status?.Equals("Aprovada", StringComparison.OrdinalIgnoreCase) == true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao verificar status da proposta {PropostaId}", propostaId);
            return false;
        }
    }
}

public class PropostaServiceOptions
{
    public const string SectionName = "PropostaService";
    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}