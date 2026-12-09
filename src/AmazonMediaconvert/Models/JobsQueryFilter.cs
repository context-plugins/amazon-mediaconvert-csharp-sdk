using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record JobsQueryFilter
{
    /// <summary>
    /// Specify job details to filter for while performing a jobs query. You specify these filters as part of a key-value pair within the JobsQueryFilter array. The following list describes which keys are available and their possible values: * queue - Your Queue's name or ARN. * status - Your job's status. (SUBMITTED | PROGRESSING | COMPLETE | CANCELED | ERROR) * fileInput - Your input file URL, or partial input file name. * jobEngineVersionRequested - The Job engine version that you requested for your job. Valid versions are in a YYYY-MM-DD format. * jobEngineVersionUsed - The Job engine version that
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Key")]
    public Key? Key { get; init; }

    /// <summary>
    /// A list of values associated with a JobsQueryFilterKey.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Values")]
    public IReadOnlyList<string>? Values { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobsQueryFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && Values.ValueEquals(other.Values)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(Values);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
