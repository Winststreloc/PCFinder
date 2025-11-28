using System.Net;
using System.Net.Http.Headers;
using PCFinder.Contract;
using PCFinder.Interfaces.Http;

public class HttpService(HttpClient http, ITokenProvider? tokenProvider = null) : IHttpService
{
    private async Task AddJwtHeaderAsync()
    {
        if (tokenProvider == null) return;

        var token = await tokenProvider.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private static async Task<ApiResult> HandleResponse(HttpResponseMessage response)
    {
        try
        {
            if (response.IsSuccessStatusCode)
            {
                return ApiResult.Ok();
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return ApiResult.Fail("Unauthorized");
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return ApiResult.Fail("Permission denied");
            }

            var err = await response.Content.ReadAsStringAsync();
            return ApiResult.Fail(err);
        }
        catch (Exception ex)
        {
            return ApiResult.Fail($"Unexpected error: {ex.Message}");
        }
    }
    
    private static async Task<ApiResult<T>> HandleResponse<T>(HttpResponseMessage response)
    {
        try
        {
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>();
                return ApiResult<T>.Ok(data!);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return ApiResult<T>.Fail("Unauthorized");
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return ApiResult<T>.Fail("Permission denied");
            }

            var err = await response.Content.ReadAsStringAsync();
            return ApiResult<T>.Fail(err);
        }
        catch (Exception ex)
        {
            return ApiResult<T>.Fail($"Unexpected error: {ex.Message}");
        }
    }

    // --- RETRY helper ---
    private async Task<ApiResult<T>> Retry<T>(Func<Task<ApiResult<T>>> action, int attempts = 2)
    {
        ApiResult<T> result = ApiResult<T>.Fail("Unknown error");

        for (int i = 0; i < attempts; i++)
        {
            try
            {
                result = await action();

                if (result.Success)
                    return result;
            }
            catch
            {
                if (i == attempts - 1)
                    return ApiResult<T>.Fail("Network error");
            }

            await Task.Delay(200);
        }

        return result;
    }
    
    private async Task<ApiResult> Retry(Func<Task<ApiResult>> action, int attempts = 2)
    {
        var result = ApiResult.Fail("Unknown error");

        for (var i = 0; i < attempts; i++)
        {
            try
            {
                result = await action();

                if (result.Success)
                    return result;
            }
            catch
            {
                if (i == attempts - 1)
                    return ApiResult.Fail("Network error");
            }

            await Task.Delay(200);
        }

        return result;
    }

    // ----------------------------
    //          API CALLS
    // ----------------------------

    public async Task<ApiResult> GetAsync(string url)
        => await Retry(async () =>
        {
            await AddJwtHeaderAsync();
            var response = await http.GetAsync(url);
            return await HandleResponse(response);
        });

    public async Task<ApiResult<T>> GetAsync<T>(string url)
        => await Retry(async () =>
        {
            await AddJwtHeaderAsync();
            var response = await http.GetAsync(url);
            return await HandleResponse<T>(response);
        });

    public async Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest data)
        => await Retry(async () =>
        {
            await AddJwtHeaderAsync();
            var response = await http.PostAsJsonAsync(url, data);
            return await HandleResponse<TResponse>(response);
        });

    public async Task<ApiResult> PutAsync<TRequest>(string url, TRequest data)
        => await Retry(async () =>
        {
            await AddJwtHeaderAsync();
            var response = await http.PutAsJsonAsync(url, data);
            return await HandleResponse(response);
        });

    public async Task<ApiResult<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest data)
        => await Retry(async () =>
        {
            await AddJwtHeaderAsync();
            var response = await http.PutAsJsonAsync(url, data);
            return await HandleResponse<TResponse>(response);
        });

    public async Task<ApiResult<bool>> DeleteAsync(string url)
        => await Retry(async () =>
        {
            await AddJwtHeaderAsync();
            var response = await http.DeleteAsync(url);

            if (response.IsSuccessStatusCode)
                return ApiResult<bool>.Ok(true);

            return ApiResult<bool>.Fail(await response.Content.ReadAsStringAsync());
        });
}