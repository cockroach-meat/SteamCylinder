using System.Net;

using SteamCylinder.Core;
using SteamCylinder.Shared;
using SteamCylinder.Tests.Mocks;
using SteamCylinder.Services.Config;
using SteamCylinder.Services.SteamWebAPI;

namespace SteamCylinder.Tests;

[TestClass]
public sealed class SteamWebAPITests
{
    private readonly string _noGamesResult = """
{
    "response": {
        "games_count": 0,
        "games": []
    }
} 
""";

    private readonly string _oneGameResult = """
{
    "response": {
        "games_count": 1,
        "games": [
            {
                "appid": 1234,
                "name": "TestGame",
                "img_icon_url": "icon",
                "capsule_filename": "capsule.jpg"
            }
        ]
    }
}
""";

    private ISteamWebAPI GetSteamWebAPI(HttpStatusCode statusCode, string result)
    {
        Func<string, HttpResponseMessage> handler = url =>
        {
            HttpResponseMessage message = new(statusCode);
            message.Content = new StringContent(result);

            return message;
        };

        ConfigData configData = new()
        {
            Auth = new()
            {
                Id = "1000",
                WebAPIToken = "TOKEN"
            }
        };

        ApplicationBuilder builder = new();
        builder.Services.AddSingletonService<IConfig>(new ConfigMock(configData));
        builder.Services.AddSingletonService<IHttpClient>(new HttpClientMock(handler));
        builder.AddSteamWebAPI();

        return builder.Build().GetSteamWebAPI();
    }

    [TestMethod]
    public async Task GetOwnedGamesAsync_NoGames()
    {
        ISteamWebAPI webApi = GetSteamWebAPI(HttpStatusCode.OK, _noGamesResult);
        IEnumerable<SteamAppInfo> games = await webApi.GetOwnedGamesAsync();

        Assert.IsEmpty(games);
    }

    [TestMethod]
    public async Task GetOwnedGamesAsync_OneGame()
    {
        ISteamWebAPI webApi = GetSteamWebAPI(HttpStatusCode.OK, _oneGameResult);
        IEnumerable<SteamAppInfo> games = await webApi.GetOwnedGamesAsync();

        Assert.AreEqual(1, games.Count());

        SteamAppInfo appInfo = games.First();

        Assert.AreEqual(1234, appInfo.Id);
        Assert.AreEqual("TestGame", appInfo.Name);
        Assert.AreEqual("https://shared.fastly.steamstatic.com/community_assets/images/apps/1234/icon.jpg", appInfo.IconURL);
        Assert.AreEqual("https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/1234/capsule.jpg", appInfo.CapsuleURL);
    }

    [TestMethod]
    public async Task GetOwnedGamesAsync_InvalidToken()
    {
        ISteamWebAPI webApi = GetSteamWebAPI(HttpStatusCode.Unauthorized, string.Empty);

        await Assert.ThrowsAsync<HttpRequestException>(() => webApi.GetOwnedGamesAsync());
    }
}
