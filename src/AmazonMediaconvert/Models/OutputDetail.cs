using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record OutputDetail
{
    /// <summary>
    /// Duration in milliseconds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DurationInMs")]
    public int? DurationInMs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoDetails")]
    public VideoDetail? VideoDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
