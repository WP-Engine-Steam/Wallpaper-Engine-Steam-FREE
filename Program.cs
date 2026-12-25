using System.Text.Json;

var targetFps = 30;
var pauseFullscreen = true;
for (var i = 0; i + 1 < args.Length; i += 2)
{
    if (args[i] == "--fps" && int.TryParse(args[i + 1], out var parsed)) targetFps = Math.Clamp(parsed, 15, 144);
    if (args[i] == "--pause-fullscreen" && bool.TryParse(args[i + 1], out var pf)) pauseFullscreen = pf;
}

var cfg = new
{
    Version = "2.8.44",
    TargetFps = targetFps,
    PauseOnFullscreen = pauseFullscreen,
    RgbSync = new[] { "RazerChroma", "CorsairICue" },
    ResolutionPreset = "4K-MultiMonitor"
};
Console.WriteLine(JsonSerializer.Serialize(cfg, new JsonSerializerOptions { WriteIndented = true }));
