using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record MasteringDisplayColorVolume
{
    /// <summary>
    /// Blue primary chromaticity x coordinate, in units of 0.00002.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BluePrimaryX")]
    public int? BluePrimaryX { get; init; }

    /// <summary>
    /// Blue primary chromaticity y coordinate, in units of 0.00002.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BluePrimaryY")]
    public int? BluePrimaryY { get; init; }

    /// <summary>
    /// Green primary chromaticity x coordinate, in units of 0.00002.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreenPrimaryX")]
    public int? GreenPrimaryX { get; init; }

    /// <summary>
    /// Green primary chromaticity y coordinate, in units of 0.00002.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreenPrimaryY")]
    public int? GreenPrimaryY { get; init; }

    /// <summary>
    /// Maximum display mastering luminance, in units of 0.0001 cd/m².
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxLuminance")]
    public int? MaxLuminance { get; init; }

    /// <summary>
    /// Minimum display mastering luminance, in units of 0.0001 cd/m².
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinLuminance")]
    public int? MinLuminance { get; init; }

    /// <summary>
    /// Red primary chromaticity x coordinate, in units of 0.00002.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedPrimaryX")]
    public int? RedPrimaryX { get; init; }

    /// <summary>
    /// Red primary chromaticity y coordinate, in units of 0.00002.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedPrimaryY")]
    public int? RedPrimaryY { get; init; }

    /// <summary>
    /// White point chromaticity x coordinate, in units of 0.00002.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WhitePointX")]
    public int? WhitePointX { get; init; }

    /// <summary>
    /// White point chromaticity y coordinate, in units of 0.00002.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WhitePointY")]
    public int? WhitePointY { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
