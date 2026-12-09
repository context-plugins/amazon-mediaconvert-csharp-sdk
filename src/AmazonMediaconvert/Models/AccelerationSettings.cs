using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record AccelerationSettings
{
    /// <summary>
    /// Specify the conditions when the service will run your job with accelerated transcoding.
    /// </summary>
    [JsonPropertyName("Mode")]
    public required ModeAwsElementalMediaConvertJobTemplatesApi Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
