using SteamCylinder.Core;

namespace SteamCylinder.Services.AuthManager;

public enum AuthResult
{
    Success,
    InvalidPassword,
    SteamGuardCodeNeeded,
    InvalidSteamGuardCode
}

public interface IAuthManager : IService
{
    bool HasCachedCredentials();
    Task<bool> LoginWithCachedCredentials();

    IAuthManager SetUsername(string username);
    IAuthManager SetPassword(string password);
    IAuthManager SetSteamGuardCode(string code);
    IAuthManager SetSteamWebAPIToken(string token);

    Task<AuthResult> AuthenticateAsync();
    Task<bool> ValidateSteamWebAPITokenAsync();

    void SaveCredentials();
}
