namespace SteamCylinder.Shared;

public class SteamAppInfo
{
    public int Id { get; set; } = 0;
    public string Name { get; set; } = string.Empty;
    public string Developer { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string Directory { get; set; } = string.Empty;
    public string ExecutableName { get; set; } = string.Empty;
    public string ExecutablePath { get => Path.Combine(Directory ?? string.Empty, ExecutableName ?? string.Empty); }
    public bool IsInstalled { get; set; }
    
    public string IconURL
    {
        get => $"https://shared.fastly.steamstatic.com/community_assets/images/apps/{Id}/{field}.jpg";
        set => field = value;
    } = string.Empty;

    public string CapsuleURL
    {
        get => $"https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/{Id}/{field}";
        set => field = value;
    } = string.Empty;

    public SteamAppInfo MergeWith(SteamAppInfo other)
    {
        if (Id == 0)
            Id = other.Id;

        if (Name.Length == 0)
            Name = other.Name;

        if (Developer.Length == 0)
            Developer = other.Developer;

        if (Publisher.Length == 0)
            Publisher = other.Publisher;

        if (Directory.Length == 0)
            Directory = other.Directory;

        if (ExecutableName.Length == 0)
            ExecutableName = other.ExecutableName;

        if (IconURL.Length == 0)
            IconURL = other.IconURL;

        if (CapsuleURL.Length == 0)
            CapsuleURL = other.CapsuleURL;

        if (!IsInstalled)
            IsInstalled = other.IsInstalled;

        return this;
    }
}
