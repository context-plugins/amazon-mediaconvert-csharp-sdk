namespace AmazonMediaconvert.Requests.Presets;

/// <summary>
/// The inputs of the GetPreset operation.
/// </summary>
public sealed record GetPresetRequest
{
    /// <summary>
    /// The name of the preset.
    /// </summary>
    public required string Name { get; init; }
}
