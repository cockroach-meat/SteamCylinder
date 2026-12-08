namespace SteamCylinder.Core;

public class HttpClientProxy(HttpClient httpClient) : IHttpClient
{
    public HttpClient HttpClient { get; set; } = httpClient;

    public void Initialize(ServiceLocator serviceLocator)
    {
    }

    public async Task<HttpResponseMessage> GetAsync(string url)
    {
        return await HttpClient.GetAsync(url);
    }
}
