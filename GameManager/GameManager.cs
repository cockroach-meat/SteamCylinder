using System.Text.Json;

using SteamCylinder.Core;
using SteamCylinder.Shared;
using SteamCylinder.Services.SteamCMD;
using SteamCylinder.Services.SteamWebAPI;

namespace SteamCylinder.Services.GameManager;

public sealed class GameManager : IGameManager
{
    private ISteamCMD _steamCmd = null!;
    private ISteamWebAPI _webApi = null!;

    public void Initialize(ServiceLocator serviceLocator)
    {
        _steamCmd = serviceLocator.Get<ISteamCMD>();
        _webApi = serviceLocator.Get<ISteamWebAPI>();
    }

    public async Task<SteamAppInfo> GetGameInfoAsync(int appId)
    {
        string infoPath = Path.Combine(_steamCmd.GetInstallDirectory(), appId.ToString(), "appinfo.json");

        if (File.Exists(infoPath))
        {
            return JsonSerializer.Deserialize<SteamAppInfo>(await File.ReadAllTextAsync(infoPath)) ?? new();
        }

        return await _steamCmd.GetAppInfoAsync(appId);
    }

    public async Task<IEnumerable<SteamAppInfo>> GetAvailableGamesAsync(bool full = false)
    {
        List<SteamAppInfo> apps = new();

        IEnumerable<SteamAppInfo> ownedGames = await _webApi.GetOwnedGamesAsync();
        int[] notInstalled = ownedGames.Where(g => !Directory.Exists(Path.Combine(_steamCmd.GetInstallDirectory(), g.Id.ToString()))).Select(g => g.Id).ToArray();
        IEnumerable<SteamAppInfo> notInstalledGames = full ? (await _steamCmd.GetAppsInfoAsync(notInstalled)) : [];

        foreach (SteamAppInfo appInfo in ownedGames)
        {
            appInfo.IsInstalled = !notInstalled.Contains(appInfo.Id);
            Console.WriteLine($"Processing {appInfo.Id}");

            if (appInfo.IsInstalled)
            {
                appInfo.MergeWith(await GetGameInfoAsync(appInfo.Id));
            }
            else if (full)
            {
                appInfo.MergeWith(notInstalledGames.First(g => g.Id == appInfo.Id));
            }

            Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(appInfo));
            apps.Add(appInfo);
        }

        return apps;
    }

    public async Task<IEnumerable<SteamAppInfo>> GetInstalledGamesAsync()
    {
        List<SteamAppInfo> apps = new();

        foreach (string directory in Directory.EnumerateDirectories(_steamCmd.GetInstallDirectory()))
        {
            string appInfoPath = Path.Combine(_steamCmd.GetInstallDirectory(), directory, "appinfo.json");

            if (File.Exists(appInfoPath))
            {
                apps.Add(JsonSerializer.Deserialize<SteamAppInfo>(await File.ReadAllTextAsync(appInfoPath))!);
            }
        }

        return apps;
    }

    public async Task<SteamAppInfo> InstallSteamGameAsync(int appId)
    {
        if (!(await _steamCmd.UpdateAppAsync(appId)))
        {
            throw new GameManagerException("Game installation failed. SteamCMD output:" + Environment.NewLine + _steamCmd.Output);
        }

        SteamAppInfo gameInfo = await _steamCmd.GetAppInfoAsync(appId);
        SteamAppInfo? webGameInfo = (await _webApi.GetOwnedGamesAsync()).FirstOrDefault(a => a.Id == appId);

        if (webGameInfo is not null)
            gameInfo.MergeWith(webGameInfo);

        await File.WriteAllTextAsync(Path.Combine(_steamCmd.GetInstallDirectory(), appId.ToString(), "appinfo.json"), JsonSerializer.Serialize(gameInfo));

        return gameInfo;
    }
}
