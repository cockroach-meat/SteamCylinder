using SteamCylinder.Core;

namespace SteamCylinder.Tests.Mocks;

internal class HttpClientMock(Func<string, HttpResponseMessage> handler) : IHttpClient
{
    public void Initialize(ServiceLocator serviceLocator)
    {
    }

    public async Task<HttpResponseMessage> GetAsync(string url)
    {
        return handler(url);
    }
}
