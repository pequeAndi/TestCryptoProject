namespace BHS.Application.Interfaces.Services;

public interface IHttpClientService
{
    Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default) where T : class;
    Task<List<T>> GetListAsync<T>(string endpoint, CancellationToken cancellationToken = default) where T : class;
}
