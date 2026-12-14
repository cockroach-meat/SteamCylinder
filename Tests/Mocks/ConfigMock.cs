using SteamCylinder.Core;
using SteamCylinder.Services.Config;

namespace SteamCylinder.Tests.Mocks;

internal class ConfigMock(ConfigData data) : IConfig
{
    public string FilePath { get; set; } = string.Empty;
    public ConfigData Data { get; set; } = data;

    public void Initialize(ServiceLocator serviceLocator)
    {
    }

    public void Save()
    {
    }

    public void Load()
    {
    }
}
