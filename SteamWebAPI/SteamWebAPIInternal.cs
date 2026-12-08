using System.Web;
using System.Text.Json;
using System.Collections.Specialized;

namespace SteamCylinder.Services.SteamWebAPI;

public partial class SteamWebAPI : ISteamWebAPI
{
    private readonly string _baseUrl = "https://api.steampowered.com";
    private readonly HttpClient _client = new();

    private async Task<T?> RequestAsync<T>(string method, IDictionary<string, object> parameters)
    {
        UriBuilder builder = new($"{_baseUrl}/{method}");
        builder.Port = -1;

        NameValueCollection query = HttpUtility.ParseQueryString(string.Empty);
        query["key"] = _token;

        foreach (KeyValuePair<string, object> valuePair in parameters)
            query[valuePair.Key] = valuePair.Value.ToString();

        builder.Query = query.ToString();

        using HttpResponseMessage response = await _client.GetAsync(builder.ToString());
        response.EnsureSuccessStatusCode();

        return JsonSerializer.Deserialize<T>(await response.Content.ReadAsStringAsync());
    }
}
