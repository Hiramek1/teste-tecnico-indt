namespace Bmg.Contratacao.Infra.Data.Setup.Api;
public interface IHttpClientWrapper
{
    Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default) where T : class;
    Task<T?> PostAsync<T>(string endpoint, object? payload = null, CancellationToken cancellationToken = default) where T : class;
    Task<T?> PutAsync<T>(string endpoint, object? payload = null, CancellationToken cancellationToken = default) where T : class;
    Task<bool> DeleteAsync(string endpoint, CancellationToken cancellationToken = default);
    Task<bool> HeadAsync(string endpoint, CancellationToken cancellationToken = default);
}
