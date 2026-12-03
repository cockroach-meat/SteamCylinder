using System.Reflection;

namespace SteamCylinder.Shared;

public static class PathUtility
{
    public static string ExecutablePath { get; } = Assembly.GetExecutingAssembly().Location;
    public static string ExecutableDirectory { get; } = Path.GetDirectoryName(ExecutablePath)!;

    public static string ResolvePath(string path) =>
        Path.IsPathRooted(path) ? path : Path.Combine(ExecutableDirectory, path);
}
