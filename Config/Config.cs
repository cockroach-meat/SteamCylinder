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
    }

    public async Task LoadAsync()
    {
        if (File.Exists(FilePath))
        {
            Data = JsonSerializer.Deserialize<ConfigData>(await File.ReadAllTextAsync(FilePath)) ?? new();
        }
        else
        {
            Data = new();
            await SaveAsync();
        }
    }

    public async Task SaveAsync()
    {
        await File.WriteAllTextAsync(FilePath, JsonSerializer.Serialize(Data));
    }
}
