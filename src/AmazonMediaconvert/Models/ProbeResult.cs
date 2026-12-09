using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record ProbeResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Container")]
    public ContainerAwsElementalMediaConvertOperationsApi? Container { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata")]
    public Metadata? Metadata { get; init; }

    /// <summary>
    /// An array containing track mapping information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrackMappings")]
    public IReadOnlyList<TrackMapping>? TrackMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProbeResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Container.ValueEquals(other.Container)
            && Metadata.ValueEquals(other.Metadata)
            && TrackMappings.ValueEquals(other.TrackMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Container);
        hash.AddValue(Metadata);
        hash.AddValue(TrackMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
