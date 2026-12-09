using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record Policy
{
    /// <summary>
    /// Allow or disallow jobs that specify HTTP inputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpInputs")]
    public HttpInputs? HttpInputs { get; init; }

    /// <summary>
    /// Allow or disallow jobs that specify HTTPS inputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpsInputs")]
    public HttpsInputs? HttpsInputs { get; init; }

    /// <summary>
    /// Allow or disallow jobs that specify Amazon S3 inputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Inputs")]
    public S3Inputs? S3Inputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
