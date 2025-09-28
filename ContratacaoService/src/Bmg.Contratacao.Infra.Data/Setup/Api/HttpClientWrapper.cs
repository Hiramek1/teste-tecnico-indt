using Microsoft.Extensions.Logging;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Bmg.Contratacao.Infra.Data.Setup.Api;

public class HttpClientWrapper : IHttpClientWrapper
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpClientWrapper> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public HttpClientWrapper(HttpClient httpClient, ILogger<HttpClientWrapper> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default) where T : class
    {
        return await ExecuteRequestAsync<T>(HttpMethod.Get, endpoint, null, cancellationToken);
    }

    public async Task<T?> PostAsync<T>(string endpoint, object? payload = null, CancellationToken cancellationToken = default) where T : class
    {
        return await ExecuteRequestAsync<T>(HttpMethod.Post, endpoint, payload, cancellationToken);
    }

    public async Task<T?> PutAsync<T>(string endpoint, object? payload = null, CancellationToken cancellationToken = default) where T : class
    {
        return await ExecuteRequestAsync<T>(HttpMethod.Put, endpoint, payload, cancellationToken);
    }

    public async Task<bool> DeleteAsync(string endpoint, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await ExecuteHttpRequestAsync(HttpMethod.Delete, endpoint, null, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao executar DELETE {Endpoint}", endpoint);
            return false;
        }
    }

    public async Task<bool> HeadAsync(string endpoint, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await ExecuteHttpRequestAsync(HttpMethod.Head, endpoint, null, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao executar HEAD {Endpoint}", endpoint);
            return false;
        }
    }

    private async Task<T?> ExecuteRequestAsync<T>(HttpMethod method, string endpoint, object? payload, CancellationToken cancellationToken) where T : class
    {
        try
        {
            var response = await ExecuteHttpRequestAsync(method, endpoint, payload, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Recurso não encontrado: {Method} {Endpoint}", method, endpoint);
                return null;
            }

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(content))
            {
                _logger.LogWarning("Resposta vazia recebida de {Method} {Endpoint}", method, endpoint);
                return null;
            }

            var result = JsonSerializer.Deserialize<T>(content, _jsonOptions);

            _logger.LogDebug("Sucesso {Method} {Endpoint} - Status: {StatusCode}",
                method, endpoint, response.StatusCode);

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Erro de rede ao executar {Method} {Endpoint}", method, endpoint);
            throw;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout ao executar {Method} {Endpoint}", method, endpoint);
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Erro de deserialização ao executar {Method} {Endpoint}", method, endpoint);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado ao executar {Method} {Endpoint}", method, endpoint);
            throw;
        }
    }

    private async Task<HttpResponseMessage> ExecuteHttpRequestAsync(HttpMethod method, string endpoint, object? payload, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, endpoint);

        if (payload != null && (method == HttpMethod.Post || method == HttpMethod.Put || method == HttpMethod.Patch))
        {
            var json = JsonSerializer.Serialize(payload, _jsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        _logger.LogDebug("Executando {Method} {Endpoint}", method, endpoint);

        var response = await _httpClient.SendAsync(request, cancellationToken);

        _logger.LogDebug("Resposta recebida {Method} {Endpoint} - Status: {StatusCode}",
            method, endpoint, response.StatusCode);

        return response;
    }
}