using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record Queues2017829Request
{
    /// <summary>
    /// Specify the maximum number of jobs your queue can process concurrently. For on-demand queues, the value you enter is constrained by your service quotas for Maximum concurrent jobs, per on-demand queue and Maximum concurrent jobs, per account. For reserved queues, specify the number of jobs you can process concurrently in your reservation plan instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConcurrentJobs")]
    public int? ConcurrentJobs { get; init; }

    /// <summary>
    /// Optional. A description of the queue that you are creating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specify the maximum number of Elemental Inference feeds MediaConvert can process concurrently.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumConcurrentFeeds")]
    public int? MaximumConcurrentFeeds { get; init; }

    /// <summary>
    /// The name of the queue that you are creating.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the pricing plan for the queue is on-demand or reserved. For on-demand, you pay per minute, billed in increments of .01 minute. For reserved, you pay for the transcoding capacity of the entire queue, regardless of how much or how little you use it. Reserved pricing requires a 12-month commitment. When you use the API to create a queue, the default is on-demand.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PricingPlan")]
    public PricingPlanQueues2017829Request? PricingPlan { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationPlanSettings")]
    public ReservationPlanSettings? ReservationPlanSettings { get; init; }

    /// <summary>
    /// Initial state of the queue. If you create a paused queue, then jobs in that queue won't begin.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusQueues2017829Request? Status { get; init; }

    /// <summary>
    /// The tags that you want to add to the resource. You can tag resources with a key-value pair or with only a key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Queues2017829Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConcurrentJobs.ValueEquals(other.ConcurrentJobs)
            && Description.ValueEquals(other.Description)
            && MaximumConcurrentFeeds.ValueEquals(other.MaximumConcurrentFeeds)
            && Name.ValueEquals(other.Name)
            && PricingPlan.ValueEquals(other.PricingPlan)
            && ReservationPlanSettings.ValueEquals(other.ReservationPlanSettings)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConcurrentJobs);
        hash.AddValue(Description);
        hash.AddValue(MaximumConcurrentFeeds);
        hash.AddValue(Name);
        hash.AddValue(PricingPlan);
        hash.AddValue(ReservationPlanSettings);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
