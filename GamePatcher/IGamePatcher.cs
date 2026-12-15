using SteamCylinder.Core;

namespace SteamCylinder.Services.GamePatcher;

public interface IGamePatcher : IService {
    Task EnsureDownloadGBEAsync();
    Task InjectGBEAsync(int appId);
}
