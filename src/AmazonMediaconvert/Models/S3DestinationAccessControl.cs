using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record S3DestinationAccessControl
{
    /// <summary>
    /// Choose an Amazon S3 canned ACL for MediaConvert to apply to this output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CannedAcl")]
    public CannedAcl? CannedAcl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
