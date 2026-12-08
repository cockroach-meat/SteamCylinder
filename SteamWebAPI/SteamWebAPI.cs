using SteamCylinder.Core;
using SteamCylinder.Shared;
using SteamCylinder.Services.Config;

namespace SteamCylinder.Services.SteamWebAPI;

public partial class SteamWebAPI : ISteamWebAPI
{
    private IConfig _config = null!;
    private IHttpClient _httpClient = null!;

    private string _token { get => _config.Data?.Auth?.WebAPIToken ?? string.Empty; }
    private string _steamid { get => _config.Data?.Auth?.Id ?? string.Empty; }

    public void Initialize(ServiceLocator serviceLocator)
    {
        _config = serviceLocator.Get<IConfig>();
        _httpClient = serviceLocator.Get<IHttpClient>();
    }

    public async Task<IEnumerable<SteamAppInfo>> GetOwnedGamesAsync()
    {
        return (
                    await RequestAsync<Models.ResponseModel<Models.GameListModel>>(
                        "IPlayerService/GetOwnedGames/v0001",
                        new Dictionary<string, object>()
                        {
                            { "steamid", _steamid },
                            { "include_all_free_games", true },
                            { "include_family_licenses", true },
                            { "include_free_sub", true },
                            { "include_appinfo", true },
                            { "include_extended_appinfo", true }
                        }
                    )
                )?.response?.games?.Select(g => new SteamAppInfo()
                {
                    Id = g.appid,
                    Name = g.name ?? string.Empty,
                    IconURL = g.img_icon_url ?? string.Empty,
                    CapsuleURL = g.capsule_filename ?? string.Empty
                }) ?? [];
    }
}
