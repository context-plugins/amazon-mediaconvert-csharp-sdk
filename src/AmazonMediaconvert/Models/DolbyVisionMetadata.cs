using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record DolbyVisionMetadata
{
    /// <summary>
    /// Whether a Dolby Vision component is present in the track.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseLayer")]
    public BaseLayer? BaseLayer { get; init; }

    /// <summary>
    /// Whether a Dolby Vision component is present in the track.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnhancementLayer")]
    public EnhancementLayer? EnhancementLayer { get; init; }

    /// <summary>
    /// The Dolby Vision level, which indicates the maximum resolution and frame rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Level")]
    public int? Level { get; init; }

    /// <summary>
    /// The Dolby Vision profile, for example 5, 7, or 8. The profile determines the layer structure and playback compatibility of the content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Profile")]
    public int? Profile { get; init; }

    /// <summary>
    /// Whether a Dolby Vision component is present in the track.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rpu")]
    public Rpu? Rpu { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
