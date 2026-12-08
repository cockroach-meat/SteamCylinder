using System.Diagnostics;
using System.Text.RegularExpressions;

namespace SteamCylinder.Services.SteamCMD;

public sealed partial class SteamCMD : ISteamCMD
{
    public string Output { get; private set; } = string.Empty;
    public bool IsSteamGuardCodeNeeded { get; private set; } = false;

    private string RemoveAnsi(string input)
    {
        return Regex.Replace(input, @"\x1b\[\d+m", "");
    }

    private async Task ExecuteCommandAsync(string command, string commandPre = "", bool raw = false)
    {
        Process process = new();
        process.StartInfo.RedirectStandardInput = true;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.FileName = _executableFileName;

        if (raw)
        {
            process.StartInfo.Arguments = $"{command} +quit";
        }
        else
        {
            process.StartInfo.Arguments = (string.IsNullOrEmpty(commandPre) ? "" : "+" + commandPre) + " +@sSteamCmdForcePlatformType " + (_platform == SteamCMDPlatform.Windows ? "windows" : "linux");

            if (_loggedIn)
            {
                process.StartInfo.Arguments += $" +login \"{_username}\" \"{_password}\"";
            }

            process.StartInfo.Arguments += $" +{command} +quit";
        }

        Console.WriteLine("Running SteamCMD with " + process.StartInfo.Arguments);

        process.Start();

        process.OutputDataReceived += (_, eventArgs) =>
        {
            Output += eventArgs.Data + Environment.NewLine;
        };

        process.BeginOutputReadLine();
        await process.StandardInput.WriteLineAsync();
        await process.StandardInput.DisposeAsync();

        await process.WaitForExitAsync();
    }

    private bool OutputContains(params string[] queries)
    {
        foreach (string query in queries)
        {
            if (Output.Contains(query))
                return true;
        }

        return false;
    }
}
