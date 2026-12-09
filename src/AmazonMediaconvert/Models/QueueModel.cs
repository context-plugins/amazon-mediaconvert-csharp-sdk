using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record QueueModel
{
    /// <summary>
    /// An identifier for this resource that is unique within all of AWS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The maximum number of jobs your queue can process concurrently.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConcurrentJobs")]
    public int? ConcurrentJobs { get; init; }

    /// <summary>
    /// The timestamp in epoch seconds for when you created the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// An optional description that you create for each queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp in epoch seconds for when you most recently updated the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdated")]
    public DateTimeOffset? LastUpdated { get; init; }

    /// <summary>
    /// Specify the maximum number of Elemental Inference feeds MediaConvert can process concurrently.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumConcurrentFeeds")]
    public int? MaximumConcurrentFeeds { get; init; }

    /// <summary>
    /// A name that you create for each queue. Each name must be unique within your account.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the pricing plan for the queue is on-demand or reserved. For on-demand, you pay per minute, billed in increments of .01 minute. For reserved, you pay for the transcoding capacity of the entire queue, regardless of how much or how little you use it. Reserved pricing requires a 12-month commitment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PricingPlan")]
    public PricingPlan? PricingPlan { get; init; }

    /// <summary>
    /// The estimated number of jobs with a PROGRESSING status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgressingJobsCount")]
    public int? ProgressingJobsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationPlan")]
    public ReservationPlan? ReservationPlan { get; init; }

    /// <summary>
    /// A list of any service overrides applied by MediaConvert to the settings that you have configured. If you see any overrides, we recommend that you contact AWS Support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceOverrides")]
    public IReadOnlyList<ServiceOverride>? ServiceOverrides { get; init; }

    /// <summary>
    /// Queues can be ACTIVE or PAUSED. If you pause a queue, the service won't begin processing jobs in that queue. Jobs that are running when you pause the queue continue to run until they finish or result in an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusQueue? Status { get; init; }

    /// <summary>
    /// The estimated number of jobs with a SUBMITTED status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubmittedJobsCount")]
    public int? SubmittedJobsCount { get; init; }

    /// <summary>
    /// Specifies whether this on-demand queue is system or custom. System queues are built in. You can't modify or delete system queues. You can create and modify custom queues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAwsElementalMediaConvertQueuesApi? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueueModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && ConcurrentJobs.ValueEquals(other.ConcurrentJobs)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Description.ValueEquals(other.Description)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && MaximumConcurrentFeeds.ValueEquals(other.MaximumConcurrentFeeds)
            && Name.ValueEquals(other.Name)
            && PricingPlan.ValueEquals(other.PricingPlan)
            && ProgressingJobsCount.ValueEquals(other.ProgressingJobsCount)
            && ReservationPlan.ValueEquals(other.ReservationPlan)
            && ServiceOverrides.ValueEquals(other.ServiceOverrides)
            && Status.ValueEquals(other.Status)
            && SubmittedJobsCount.ValueEquals(other.SubmittedJobsCount)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(ConcurrentJobs);
        hash.AddValue(CreatedAt);
        hash.AddValue(Description);
        hash.AddValue(LastUpdated);
        hash.AddValue(MaximumConcurrentFeeds);
        hash.AddValue(Name);
        hash.AddValue(PricingPlan);
        hash.AddValue(ProgressingJobsCount);
        hash.AddValue(ReservationPlan);
        hash.AddValue(ServiceOverrides);
        hash.AddValue(Status);
        hash.AddValue(SubmittedJobsCount);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
