using SteamCylinder.Core;
using SteamCylinder.Shared;

namespace SteamCylinder.Services.GameManager;

public interface IGameManager : IService
{
    Task<SteamAppInfo> GetGameInfoAsync(int appId);
    Task<IEnumerable<SteamAppInfo>> GetAvailableGamesAsync(bool full = false);
    Task<IEnumerable<SteamAppInfo>> GetInstalledGamesAsync();
    Task<SteamAppInfo> InstallSteamGameAsync(int appId);
}
