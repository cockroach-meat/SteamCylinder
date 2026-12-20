using System.Diagnostics;

using SharpCompress.Common;
using SharpCompress.Archives;
using SharpCompress.Archives.SevenZip;

using SteamCylinder.Core;
using SteamCylinder.Shared;
using SteamCylinder.Services.Config;
using SteamCylinder.Services.SteamCMD;

namespace SteamCylinder.Services.GamePatcher;

public class GamePatcher : IGamePatcher
{
    private IConfig _config = null!;
    private ISteamCMD _steamCmd = null!;
    private IHttpClient _httpClient = null!;

    private readonly string _defaultGbeUrl = "https://github.com/Detanup01/gbe_fork/releases/download/release-2026_09_27/emu-win-release-vs22.7z"; 
    private readonly string _gbeDirectory = PathUtility.ResolvePath("gbe");

    public void Initialize(ServiceLocator serviceLocator)
    {
        _config = serviceLocator.Get<IConfig>();
        _steamCmd = serviceLocator.Get<ISteamCMD>();
        _httpClient = serviceLocator.Get<IHttpClient>();
    }

    public async Task EnsureDownloadGBEAsync()
    {
        if (Directory.Exists(Path.Combine(_gbeDirectory, "release")))
            return;

        Directory.CreateDirectory(_gbeDirectory);
        Console.WriteLine("sisi masisi");

        string archivePath = Path.Combine(Path.GetTempPath(), "gbe.7z");
        await File.WriteAllBytesAsync(archivePath, await _httpClient.GetByteArrayAsync(_config.Data.UrlOverride.GbeUrl ?? _defaultGbeUrl));

        if (!File.Exists(archivePath))
            throw new FileNotFoundException(archivePath);

        DictionarySizeLimits.Lzma2 = long.MaxValue;

        Console.WriteLine("sisi masisi 2");

        await using (IAsyncArchive archive = await SevenZipArchive.OpenAsyncArchive(archivePath))
        {
            await foreach (IArchiveEntry entry in archive.EntriesAsync)
            {
                if (entry.IsDirectory)
                    continue;

                await entry.WriteToDirectoryAsync(_gbeDirectory, new ExtractionOptions
                {
                    ExtractFullPath = true,
                    Overwrite = true
                });
            }
        }

        File.Delete(archivePath);
    }

    private string? FindSteamAPIDLL(string directory)
    {
        foreach (string file in Directory.EnumerateFiles(directory))
        {
            string fileName = Path.GetFileName(file);
            if (fileName == "steam_api.dll" || fileName == "steam_api64.dll")
                return file;
        }

        foreach (string dir in Directory.EnumerateDirectories(directory))
        {
            string? result = FindSteamAPIDLL(dir);
            if (result is not null)
                return result;
        }

        return null;
    }

    private async Task CopyFileAsync(string sourcePath, string destinationPath)
    {
        using (Stream source = File.Open(sourcePath, FileMode.Open))
        {
            using (Stream destination = File.Open(destinationPath, FileMode.OpenOrCreate))
            {
                await source.CopyToAsync(destination);
            }
        }
    }

    public async Task InjectGBEAsync(int appId)
    {
        string gameDirectory = Path.Combine(_steamCmd.GetInstallDirectory(), appId.ToString());

        if (!Directory.Exists(gameDirectory))
        {
            throw new DirectoryNotFoundException(gameDirectory);
        }

        string? steamApiDll = FindSteamAPIDLL(gameDirectory);
        if (steamApiDll is null)
            throw new FileNotFoundException("steam_api.dll or steam_api64.dll");

        Console.WriteLine($"Found steam api dll: {steamApiDll}");

        string steamSettingsDirectory = Path.Combine(gameDirectory, "steam_settings");
        Directory.CreateDirectory(steamSettingsDirectory);

        await File.WriteAllTextAsync(Path.Combine(steamSettingsDirectory, "steam_appid.txt"), appId.ToString());

        string gbeDll = Path.Combine(_gbeDirectory, "release", "experimental");
        string generateInterfaces = Path.Combine(_gbeDirectory, "release", "tools", "generate_interfaces", "generate_interfaces_");

        if (Path.GetFileName(steamApiDll) == "steam_api64.dll")
        {
            gbeDll = Path.Combine(gbeDll, "x64", "steam_api64.dll");
            generateInterfaces += "x64.exe";
        }
        else
        {
            gbeDll = Path.Combine(gbeDll, "x86", "steam_api.dll");
            generateInterfaces += "x86.exe";
        }

        Console.WriteLine($"gbe dll: {gbeDll}{Environment.NewLine}generate interfaces: {generateInterfaces}");

        ProcessStartInfo startInfo = _config.WrapExecutable(generateInterfaces, steamApiDll);
        startInfo.WorkingDirectory = steamSettingsDirectory;

        Process process = Process.Start(startInfo)!;
        await process.WaitForExitAsync();

        Console.WriteLine("copying gbe dll...");

        await CopyFileAsync(steamApiDll, steamApiDll + ".original");
        await CopyFileAsync(gbeDll, steamApiDll);
    }
}
