using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record DolbyVisionLevel6Metadata
{
    /// <summary>
    /// Maximum Content Light Level. Static HDR metadata that corresponds to the brightest pixel in the entire stream. Measured in nits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCll")]
    public int? MaxCll { get; init; }

    /// <summary>
    /// Maximum Frame-Average Light Level. Static HDR metadata that corresponds to the highest frame-average brightness in the entire stream. Measured in nits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxFall")]
    public int? MaxFall { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
