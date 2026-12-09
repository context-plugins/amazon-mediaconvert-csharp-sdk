using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record JobMessages
{
    /// <summary>
    /// List of messages that are informational only and don't indicate a problem with your job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Info")]
    public IReadOnlyList<string>? Info { get; init; }

    /// <summary>
    /// List of messages that warn about conditions that might cause your job not to run or to fail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Warning")]
    public IReadOnlyList<string>? Warning { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobMessages? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Info.ValueEquals(other.Info)
            && Warning.ValueEquals(other.Warning)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Info);
        hash.AddValue(Warning);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
