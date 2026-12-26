using System.Text.RegularExpressions;

using SteamCylinder.Core;
using SteamCylinder.Shared;
using SteamCylinder.Services.Config;

namespace SteamCylinder.Services.SteamCMD;

public sealed partial class SteamCMD : ISteamCMD
{
    private readonly Regex _idRegex = new(@"Logging in user '.+' \[U:1:(\d+)\]", RegexOptions.Singleline | RegexOptions.Compiled);

    private readonly string _steamCmdStandardLocation = PathUtility.ResolvePath("steamcmd");
    private string _executableFileName = string.Empty;

    private string _installDirectory = string.Empty;
    private SteamCMDPlatform _platform = SteamCMDPlatform.Windows; //OperatingSystem.IsWindows() ? SteamCMDPlatform.Windows : SteamCMDPlatform.Linux;

    private bool _loggedIn = false;
    private string _username = string.Empty;
    private string _password = string.Empty;

    public bool IsInstalled { get => File.Exists(GetExecutablePath()); }

    private IConfig _config = null!;
    private IHttpClient _httpClient = null!;

    public void Initialize(ServiceLocator serviceLocator)
    {
        _config = serviceLocator.Get<IConfig>();
        _httpClient = serviceLocator.Get<IHttpClient>();

        SetInstallDirectory(PathUtility.ResolvePath(_config.Data.LibraryLocation));
    }

    public string GetInstallDirectory() => _installDirectory;

    public ISteamCMD SetInstallDirectory(string installDirectory)
    {
        _installDirectory = installDirectory;

        if (!Directory.Exists(installDirectory))
        {
            Directory.CreateDirectory(installDirectory);
        }

        return this;
    }

    public ISteamCMD SetPlatform(SteamCMDPlatform platform)
    {
        _platform = platform;

        return this;
    }

    public async Task<bool> AuthenticateAnonymousAsync()
    {
        _username = "anonymous";
        _loggedIn = true;

        return true;
    }

    public async Task<bool> AuthenticateAsync(string username, string password = "")
    {
        _username = username;
        _password = password;

        await ExecuteCommandAsync($"login \"{username}\" {(password.Length == 0 ? "": ("\"" + password + "\""))} +@NoPromptForPassword 1");

        if (string.IsNullOrEmpty(_config.Data.Auth.Id))
        {
            Match match = _idRegex.Match(Output);

            if (match.Success)
            {
                // v3 to v4
                _config.Data.Auth.Id = (76561197960265728 + int.Parse(match.Groups[1].ToString())).ToString();
                _config.Save();
            }
        }

        if (OutputContains("Steam Guard code:"))
        {
            IsSteamGuardCodeNeeded = true;
            return false;
        }

        if (OutputContains("ERROR"))
        {
            return false;
        }

        _loggedIn = true;
        return true;
    }

    public async Task<bool> SetSteamGuardCodeAsync(string code)
    {
        await ExecuteCommandAsync($"set_steam_guard_code \"{code}\" +login \"{_username}\" \"{_password}\"");

        if (OutputContains("ERROR", "invalid"))
        {
            IsSteamGuardCodeNeeded = false;
            _loggedIn = true;
            return true;
        }

        return false;
    }

    public async Task<bool> UpdateAppAsync(int appId, bool validate = true)
    {
        await ExecuteCommandAsync($"app_update {appId}{(validate ? " validate" : string.Empty)}", $"force_install_dir \"{Path.Combine(_installDirectory, appId.ToString())}\"");
        
        return OutputContains("Success");
    }
}
