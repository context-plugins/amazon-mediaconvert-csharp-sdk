using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Presets;

/// <summary>
/// The inputs of the UpdatePreset operation.
/// </summary>
public sealed record UpdatePresetRequest
{
    /// <summary>
    /// The name of the preset you are modifying.
    /// </summary>
    public required string Name { get; init; }

    public Presets2017829RequestUpdatePreset? Body { get; init; }
}
