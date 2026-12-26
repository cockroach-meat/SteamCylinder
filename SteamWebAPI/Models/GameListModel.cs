namespace SteamCylinder.Services.SteamWebAPI.Models;

internal class GameListModel
{
    public int game_count { get; set; }
    public IEnumerable<GameModel>? games { get; set; }
}

