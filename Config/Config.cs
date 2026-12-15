using System.Text.Json;
using System.Diagnostics;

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

    public ProcessStartInfo WrapExecutable(string fileName, string arguments)
    {
        ProcessStartInfo startInfo = new();

        if (OperatingSystem.IsLinux())
        {
            startInfo.FileName = Data.LinuxExeLauncher;
            startInfo.Arguments = $"\"{fileName}\" {arguments}";
        }
        else
        {
            startInfo.FileName = fileName;
            startInfo.Arguments = arguments;
        }

        return startInfo;
    }
}
