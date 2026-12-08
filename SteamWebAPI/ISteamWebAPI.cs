using SteamCylinder.Core;
using SteamCylinder.Shared;

namespace SteamCylinder.Services.SteamWebAPI;

public interface ISteamWebAPI : IService
{
    Task<IEnumerable<SteamAppInfo>> GetOwnedGamesAsync();
}
