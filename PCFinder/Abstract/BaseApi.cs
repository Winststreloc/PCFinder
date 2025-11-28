using PCFinder.Interfaces;
using PCFinder.Interfaces.Http;

namespace PCFinder.Abstract;

public abstract class BaseApi(IHttpService http)
{
    private readonly IHttpService _http = http;
    protected abstract string BaseUrl { get; }
}