using System.Text;

using Gameloop.Vdf;

using SteamCylinder.Shared;

namespace SteamCylinder.Services.SteamCMD;

public sealed partial class SteamCMD : ISteamCMD
{
    public async Task<IEnumerable<SteamAppInfo>> GetAppsInfoAsync(params int[] appIds)
    {
        List<SteamAppInfo> apps = new();

        StringBuilder builder = new();
        foreach (int appId in appIds)
            builder.Append($"+app_info_print {appId} ");

        await ExecuteCommandAsync(builder.ToString(), raw: true);

        int index = 0;
        foreach (int appId in appIds)
        {
            int startIndex = Output.IndexOf(Environment.NewLine, Output.IndexOf("AppID", index));
            int endIndex = Output.IndexOf(Environment.NewLine + "}", index) + (Environment.NewLine + "}").Length;

            // Console.WriteLine(Output.Substring(startIndex, endIndex - startIndex));

            dynamic data = VdfConvert.Deserialize(Output.Substring(startIndex, endIndex - startIndex));

            apps.Add(new()
            {
                Id = appId,
                Name = data.Value.common.name.ToString(),
                Developer = data.Value.extended.developer.ToString(),
                Publisher = data.Value.extended.publisher.ToString(),
                Directory = Path.Combine(_installDirectory, appId.ToString()),
                ExecutableName = data.Value.config.launch[0].Value.executable.ToString()
            });

            index = endIndex;
        }

        return apps;
    }

    public async Task<SteamAppInfo> GetAppInfoAsync(int appId)
    {
        await ExecuteCommandAsync($"+app_info_print {appId}", raw: true);

        int startIndex = Output.IndexOf(Environment.NewLine, Output.IndexOf("AppID"));
        int endIndex = Output.IndexOf(Environment.NewLine + "}") + (Environment.NewLine + "}").Length;

        // Console.WriteLine(Output.Substring(startIndex, endIndex - startIndex));

        dynamic data = VdfConvert.Deserialize(Output.Substring(startIndex, endIndex - startIndex));

        return new()
        {
            Id = appId,
            Name = data.Value.common.name.ToString(),
            Developer = data.Value.extended.developer.ToString(),
            Publisher = data.Value.extended.publisher.ToString(),
            Directory = Path.Combine(_installDirectory, appId.ToString()),
            ExecutableName = data.Value.config.launch[0].Value.executable.ToString()
        };
    }
}
