using System.Diagnostics;

using SteamCylinder.Core;

namespace SteamCylinder.Services.Config;

public interface IConfig : IService
{
    string FilePath { get; set; }
    ConfigData Data { get; set; }
    void Load();
    void Save();
    ProcessStartInfo WrapExecutable(string fileName, string arguments);
}
