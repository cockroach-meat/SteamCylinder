using SteamCylinder.Core;
using SteamCylinder.Services.Config;
using SteamCylinder.Services.SteamCMD;
using SteamCylinder.Services.SteamWebAPI;

namespace SteamCylinder.Services.AuthManager;

public class AuthManager : IAuthManager
{
    private IConfig _config = null!;
    private ISteamCMD _steamCmd = null!;
    private ISteamWebAPI _webApi = null!;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _code = string.Empty;
    private string _token = string.Empty;

    public void Initialize(ServiceLocator serviceLocator)
    {
        _config = serviceLocator.Get<IConfig>();
        _steamCmd = serviceLocator.Get<ISteamCMD>();
        _webApi = serviceLocator.Get<ISteamWebAPI>();
    }

    public bool HasCachedCredentials()
    {
        return !string.IsNullOrEmpty(_config.Data.Auth.Username) && !string.IsNullOrEmpty(_config.Data.Auth.WebAPIToken);
    }

    public async Task<bool> LoginWithCachedCredentials()
    {
        if (string.IsNullOrEmpty(_config.Data.Auth.Username))
            return false;

        return await _steamCmd.AuthenticateAsync(_config.Data.Auth.Username);
    }

    public IAuthManager SetUsername(string username)
    {
        _username = username;
        return this;
    }

    public IAuthManager SetPassword(string password)
    {
        _password = password;
        return this;
    }

    public IAuthManager SetSteamGuardCode(string code)
    {
        _code = code;
        return this;
    }

    public IAuthManager SetSteamWebAPIToken(string token)
    {
        _token = token;
        return this;
    }

    public async Task<AuthResult> AuthenticateAsync()
    {
        if (_steamCmd.IsSteamGuardCodeNeeded && _code.Length > 0)
        {
            await _steamCmd.SetSteamGuardCodeAsync(_code);

            if (!(await _steamCmd.AuthenticateAsync(_username, _password)))
            {
                return AuthResult.InvalidSteamGuardCode;
            }
        }

        if (!(await _steamCmd.AuthenticateAsync(_username, _password)))
        {
            return _steamCmd.IsSteamGuardCodeNeeded ? AuthResult.SteamGuardCodeNeeded : AuthResult.InvalidPassword;
        }

        return AuthResult.Success;
    }

    public async Task<bool> ValidateSteamWebAPITokenAsync()
    {
        try
        {
            await _webApi.GetOwnedGamesAsync();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public void SaveCredentials()
    {
        _config.Data.Auth.Username = _username;
        _config.Data.Auth.WebAPIToken = _token;
        _config.Save();
    }
}
