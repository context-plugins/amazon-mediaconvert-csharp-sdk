using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record NielsenConfiguration
{
    /// <summary>
    /// Nielsen has discontinued the use of breakout code functionality. If you must include this property, set the value to zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BreakoutCode")]
    public int? BreakoutCode { get; init; }

    /// <summary>
    /// Use Distributor ID to specify the distributor ID that is assigned to your organization by Nielsen.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DistributorId")]
    public string? DistributorId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
