using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record AutomatedAbrSettings
{
    /// <summary>
    /// Specify the maximum average bitrate for MediaConvert to use in your automated ABR stack. If you don't specify a value, MediaConvert uses 8,000,000 (8 mb/s) by default. The average bitrate of your highest-quality rendition will be equal to or below this value, depending on the quality, complexity, and resolution of your content. Note that the instantaneous maximum bitrate may vary above the value that you specify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAbrBitrate")]
    public int? MaxAbrBitrate { get; init; }

    /// <summary>
    /// Optional. Specify the QVBR quality level to use for all renditions in your automated ABR stack. To have MediaConvert automatically determine the quality level: Leave blank. To manually specify a quality level: Enter a value from 1 to 10. MediaConvert will use a quality level up to the value that you specify, depending on your source. For more information about QVBR quality levels, see: https://docs.aws.amazon.com/mediaconvert/latest/ug/qvbr-guidelines.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxQualityLevel")]
    public double? MaxQualityLevel { get; init; }

    /// <summary>
    /// Optional. The maximum number of renditions that MediaConvert will create in your automated ABR stack. The number of renditions is determined automatically, based on analysis of each job, but will never exceed this limit. When you set this to Auto in the console, which is equivalent to excluding it from your JSON job specification, MediaConvert defaults to a limit of 15.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxRenditions")]
    public int? MaxRenditions { get; init; }

    /// <summary>
    /// Specify the minimum average bitrate for MediaConvert to use in your automated ABR stack. If you don't specify a value, MediaConvert uses 600,000 (600 kb/s) by default. The average bitrate of your lowest-quality rendition will be near this value. Note that the instantaneous minimum bitrate may vary below the value that you specify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinAbrBitrate")]
    public int? MinAbrBitrate { get; init; }

    /// <summary>
    /// Optional. Use Automated ABR rules to specify restrictions for the rendition sizes MediaConvert will create in your ABR stack. You can use these rules if your ABR workflow has specific rendition size requirements, but you still want MediaConvert to optimize for video quality and overall file size.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rules")]
    public IReadOnlyList<AutomatedAbrRule>? Rules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedAbrSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MaxAbrBitrate.ValueEquals(other.MaxAbrBitrate)
            && MaxQualityLevel.ValueEquals(other.MaxQualityLevel)
            && MaxRenditions.ValueEquals(other.MaxRenditions)
            && MinAbrBitrate.ValueEquals(other.MinAbrBitrate)
            && Rules.ValueEquals(other.Rules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MaxAbrBitrate);
        hash.AddValue(MaxQualityLevel);
        hash.AddValue(MaxRenditions);
        hash.AddValue(MinAbrBitrate);
        hash.AddValue(Rules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
