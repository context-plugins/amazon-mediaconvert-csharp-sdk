using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record ContentLightLevel
{
    /// <summary>
    /// Maximum content light level (MaxCLL), in cd/m².
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxContentLightLevel")]
    public int? MaxContentLightLevel { get; init; }

    /// <summary>
    /// Maximum frame-average light level (MaxFALL), in cd/m².
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxFrameAverageLightLevel")]
    public int? MaxFrameAverageLightLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
