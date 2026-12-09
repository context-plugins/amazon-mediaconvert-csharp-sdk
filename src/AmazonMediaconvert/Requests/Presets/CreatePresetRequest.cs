using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Presets;

/// <summary>
/// The inputs of the CreatePreset operation.
/// </summary>
public sealed record CreatePresetRequest
{
    public Presets2017829Request? Body { get; init; }
}
