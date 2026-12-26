namespace SteamCylinder.Core;

public class HttpClientProxy(HttpClient httpClient) : IHttpClient
{
    private HttpClient _httpClient { get; set; } = httpClient;

    public void Initialize(ServiceLocator serviceLocator)
    {
    }

    public async Task<HttpResponseMessage> GetAsync(string url)
    {
        return await _httpClient.GetAsync(url);
    }

    public async Task<byte[]> GetByteArrayAsync(string url)
    {
        return await _httpClient.GetByteArrayAsync(url);
    }
}
