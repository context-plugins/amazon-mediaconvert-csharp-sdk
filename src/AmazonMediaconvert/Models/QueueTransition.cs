using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record QueueTransition
{
    /// <summary>
    /// The queue that the job was on after the transition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationQueue")]
    public string? DestinationQueue { get; init; }

    /// <summary>
    /// The queue that the job was on before the transition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceQueue")]
    public string? SourceQueue { get; init; }

    /// <summary>
    /// The time, in Unix epoch format, that the job moved from the source queue to the destination queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
