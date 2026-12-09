using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record ListQueuesResponse
{
    /// <summary>
    /// Use this string to request the next batch of queues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// List of queues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Queues")]
    public IReadOnlyList<QueueModel>? Queues { get; init; }

    /// <summary>
    /// The maximum number of jobs that MediaConvert can process at one time, across all of your on-demand queues in the current AWS Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalConcurrentJobs")]
    public int? TotalConcurrentJobs { get; init; }

    /// <summary>
    /// The remaining number of concurrent jobs that are not associated with a queue and are available to allocate to a queue. You can allocate these jobs when you create or update a queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnallocatedConcurrentJobs")]
    public int? UnallocatedConcurrentJobs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListQueuesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && Queues.ValueEquals(other.Queues)
            && TotalConcurrentJobs.ValueEquals(other.TotalConcurrentJobs)
            && UnallocatedConcurrentJobs.ValueEquals(other.UnallocatedConcurrentJobs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(Queues);
        hash.AddValue(TotalConcurrentJobs);
        hash.AddValue(UnallocatedConcurrentJobs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
