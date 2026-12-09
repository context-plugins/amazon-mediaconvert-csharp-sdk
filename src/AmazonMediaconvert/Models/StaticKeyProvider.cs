using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record StaticKeyProvider
{
    /// <summary>
    /// Relates to DRM implementation. Sets the value of the KEYFORMAT attribute. Must be 'identity' or a reverse DNS string. May be omitted to indicate an implicit value of 'identity'.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyFormat")]
    public string? KeyFormat { get; init; }

    /// <summary>
    /// Relates to DRM implementation. Either a single positive integer version value or a slash delimited list of version values (1/2/3).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyFormatVersions")]
    public string? KeyFormatVersions { get; init; }

    /// <summary>
    /// Relates to DRM implementation. Use a 32-character hexidecimal string to specify Key Value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaticKeyValue")]
    public string? StaticKeyValue { get; init; }

    /// <summary>
    /// Relates to DRM implementation. The location of the license server used for protecting content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Url")]
    public string? Url { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
