using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record ImageInserter
{
    /// <summary>
    /// Specify the images that you want to overlay on your video. The images must be PNG or TGA files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsertableImages")]
    public IReadOnlyList<InsertableImage>? InsertableImages { get; init; }

    /// <summary>
    /// Specify the reference white level, in nits, for all of your image inserter images. Use to correct brightness levels within HDR10 outputs. For 1,000 nit peak brightness displays, we recommend that you set SDR reference white level to 203 (according to ITU-R BT.2408). Leave blank to use the default value of 100, or specify an integer from 100 to 1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SdrReferenceWhiteLevel")]
    public int? SdrReferenceWhiteLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImageInserter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InsertableImages.ValueEquals(other.InsertableImages)
            && SdrReferenceWhiteLevel.ValueEquals(other.SdrReferenceWhiteLevel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InsertableImages);
        hash.AddValue(SdrReferenceWhiteLevel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
