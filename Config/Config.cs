using System.Text.Json;

using SteamCylinder.Core;
using SteamCylinder.Shared;

namespace SteamCylinder.Services.Config;

public class Config : IConfig
{
    public string FilePath { get; set; } = PathUtility.ResolvePath("config.json");

    public ConfigData Data { get; set; } = null!;

    public void Initialize(ServiceLocator serviceLocator)
    {
        Load();
    }

    public void Load()
    {
        if (File.Exists(FilePath))
        {
            Data = JsonSerializer.Deserialize<ConfigData>(File.ReadAllText(FilePath)) ?? new();
        }
        else
        {
            Data = new();
            Save();
        }
    }

    public void Save()
    {
        File.WriteAllText(FilePath, JsonSerializer.Serialize(Data));
    }
}
