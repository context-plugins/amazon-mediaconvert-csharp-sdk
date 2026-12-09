using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record MotionImageInsertionOffset
{
    /// <summary>
    /// Set the distance, in pixels, between the overlay and the left edge of the video frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageX")]
    public int? ImageX { get; init; }

    /// <summary>
    /// Set the distance, in pixels, between the overlay and the top edge of the video frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageY")]
    public int? ImageY { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
