using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record Id3Insertion
{
    /// <summary>
    /// Use ID3 tag to provide a fully formed ID3 tag in base64-encode format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id3")]
    public string? Id3 { get; init; }

    /// <summary>
    /// Provide a Timecode in HH:MM:SS:FF or HH:MM:SS;FF format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timecode")]
    public string? Timecode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
