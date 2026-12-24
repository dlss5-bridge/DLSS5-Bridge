namespace Dlss5Bridge;

public enum QualityMode
{
    Quality,
    Balanced,
    Performance,
    UltraPerformance
}

public sealed record BridgeManifest(
    string TitleId,
    string SourceNgx,
    string TargetPipeline,
    QualityMode Mode,
    string[] PostStages
);
