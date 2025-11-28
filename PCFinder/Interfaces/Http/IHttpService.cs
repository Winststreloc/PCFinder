using PCFinder.Contract;

namespace PCFinder.Interfaces.Http;

public interface IHttpService
{
    Task<ApiResult> GetAsync(string url);
    Task<ApiResult<T>> GetAsync<T>(string url);
    Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(string url,TRequest data);
    Task<ApiResult> PutAsync<TRequest>(string url, TRequest data);
    Task<ApiResult<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest data);
    Task<ApiResult<bool>> DeleteAsync(string url);
}