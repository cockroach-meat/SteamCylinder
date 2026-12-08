namespace SteamCylinder.Core;

public interface IHttpClient : IService
{
    HttpClient HttpClient { get; set; }
    Task<HttpResponseMessage> GetAsync(string url);
}
