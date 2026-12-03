using SteamCylinder.Core;

namespace SteamCylinder.Services.Config;

public interface IConfig : IService
{
    string FilePath { get; set; }
    ConfigData Data { get; set; }
    Task LoadAsync();
    Task SaveAsync();
}
