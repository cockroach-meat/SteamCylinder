using SteamCylinder.Core;
using SteamCylinder.Services.Config;
using SteamCylinder.Services.SteamCMD;
using SteamCylinder.Services.SteamWebAPI;
using SteamCylinder.Services.GameManager;
using SteamCylinder.Services.GamePatcher;
using SteamCylinder.Services.AuthManager;
using SteamCylinder.Services.UI;

ApplicationBuilder builder = new();

builder
.AddConfig()
.AddHttpClient()
.AddSteamCMD()
.AddSteamWebAPI()
.AddGameManager()
.AddGamePatcher()
.AddAuthManager()
.AddUI();

Application app = builder.Build();
app.GetUI().StartUI();
