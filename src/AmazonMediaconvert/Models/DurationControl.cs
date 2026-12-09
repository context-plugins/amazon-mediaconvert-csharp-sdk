using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record DurationControl
{
    /// <summary>
    /// Required. Denominator of the maximum allowed compression ratio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegerDurationMaximumCompressionDenominator")]
    public int? IntegerDurationMaximumCompressionDenominator { get; init; }

    /// <summary>
    /// Required. Numerator of the maximum allowed compression ratio, defined as overrun divided by target duration. For example, numerator 5 with denominator 100 means max 5% compression. Set to 0 to disable compression entirely (only trim or pad will be used).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegerDurationMaximumCompressionNumerator")]
    public int? IntegerDurationMaximumCompressionNumerator { get; init; }

    /// <summary>
    /// Maximum number of fractional milliseconds past an integer second that qualify for the trim path (frame dropping). Default is 0 (trimming disabled).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegerDurationTrimThresholdMilliseconds")]
    public int? IntegerDurationTrimThresholdMilliseconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
