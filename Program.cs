using System.Text.Json;
using Dlss5Bridge;

var title = "cyberpunk";
var mode = QualityMode.Quality;
for (var i = 0; i + 1 < args.Length; i += 2)
{
    if (args[i] == "--title") title = args[i + 1].ToLowerInvariant();
    if (args[i] == "--mode" && Enum.TryParse<QualityMode>(args[i + 1], true, out var parsed))
        mode = parsed;
}

var manifest = new BridgeManifest(
    TitleId: title,
    SourceNgx: "3.7.x / 4.5.x",
    TargetPipeline: "DLSS5-Bridge-v1.4.13",
    Mode: mode,
    PostStages: new[] { "ngx-bridge", "renodx-hdr", "reshade-lut" }
);

Console.WriteLine(JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));
