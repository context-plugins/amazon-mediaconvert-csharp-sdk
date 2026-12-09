using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record WarningGroup
{
    /// <summary>
    /// Warning code that identifies a specific warning in the job. For more information, see https://docs.aws.amazon.com/mediaconvert/latest/ug/warning_codes.html
    /// </summary>
    [JsonPropertyName("Code")]
    public required int Code { get; init; }

    /// <summary>
    /// The number of times this warning occurred in the job.
    /// </summary>
    [JsonPropertyName("Count")]
    public required int Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
