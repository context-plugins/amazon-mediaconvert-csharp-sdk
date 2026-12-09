using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record OutputGroupDetail
{
    /// <summary>
    /// Details about the output
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputDetails")]
    public IReadOnlyList<OutputDetail>? OutputDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutputGroupDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutputDetails.ValueEquals(other.OutputDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutputDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
