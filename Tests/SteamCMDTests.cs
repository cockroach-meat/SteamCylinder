using SteamCylinder.Core;
using SteamCylinder.Services.Config;
using SteamCylinder.Services.SteamCMD;

namespace SteamCylinder.Tests;

[TestClass]
public sealed class SteamCMDTests
{
    private string GetRandomDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(directory);

        return directory;
    }

    private ISteamCMD GetSteamCMD(bool token = true, string libraryLocation = "")
    {
        ConfigData configData = new()
        {
            LibraryLocation = libraryLocation,
            Auth = new()
            {
                Id = Environment.GetEnvironmentVariable("STEAM_ID"),
                WebAPIToken = token ? Environment.GetEnvironmentVariable("STEAM_WEB_API_TOKEN") : string.Empty
            }
        };

        ApplicationBuilder builder = new();
        builder.Services.AddSingletonService<IConfig>(new Mocks.ConfigMock(configData));
        builder.AddSteamCMD();

        return builder.Build().GetSteamCMD();
    }

    [TestMethod]
    public void GetOwnedGames_NoneInstalled()
    {

    }
}
