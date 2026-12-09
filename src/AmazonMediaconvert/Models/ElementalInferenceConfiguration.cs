using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record ElementalInferenceConfiguration
{
    /// <summary>
    /// A list of Elemental Inference features used in this job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Features")]
    public IReadOnlyList<Feature>? Features { get; init; }

    /// <summary>
    /// A list of Elemental Inference feeds created during this job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Feeds")]
    public IReadOnlyList<ElementalInferenceFeed>? Feeds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ElementalInferenceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Features.ValueEquals(other.Features)
            && Feeds.ValueEquals(other.Feeds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Features);
        hash.AddValue(Feeds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
