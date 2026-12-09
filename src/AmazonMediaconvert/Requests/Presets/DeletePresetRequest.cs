namespace AmazonMediaconvert.Requests.Presets;

/// <summary>
/// The inputs of the DeletePreset operation.
/// </summary>
public sealed record DeletePresetRequest
{
    /// <summary>
    /// The name of the preset to be deleted.
    /// </summary>
    public required string Name { get; init; }
}
