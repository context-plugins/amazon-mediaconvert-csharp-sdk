using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record JobTemplate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccelerationSettings")]
    public AccelerationSettings? AccelerationSettings { get; init; }

    /// <summary>
    /// An identifier for this resource that is unique within all of AWS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// An optional category you create to organize your job templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Category")]
    public string? Category { get; init; }

    /// <summary>
    /// The timestamp in epoch seconds for Job template creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// An optional description you create for each job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElementalInferenceSettings")]
    public ElementalInferenceSettings? ElementalInferenceSettings { get; init; }

    /// <summary>
    /// Optional list of hop destinations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HopDestinations")]
    public IReadOnlyList<HopDestination>? HopDestinations { get; init; }

    /// <summary>
    /// The timestamp in epoch seconds when the Job template was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdated")]
    public DateTimeOffset? LastUpdated { get; init; }

    /// <summary>
    /// A name you create for each job template. Each name must be unique within your account.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Relative priority on the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// Optional. The queue that jobs created from this template are assigned to. If you don't specify this, jobs will go to the default queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Queue")]
    public string? Queue { get; init; }

    [JsonPropertyName("Settings")]
    public required JobTemplateSettings Settings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify how often MediaConvert sends STATUS_UPDATE events to Amazon CloudWatch Events. Set the interval, in seconds, between status updates. MediaConvert sends an update at this interval from the time the service begins processing your job to the time it completes the transcode or encounters an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusUpdateInterval")]
    public StatusUpdateInterval? StatusUpdateInterval { get; init; }

    /// <summary>
    /// A job template can be of two types: system or custom. System or built-in job templates can't be modified or deleted by the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeJobTemplate? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobTemplate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccelerationSettings.ValueEquals(other.AccelerationSettings)
            && Arn.ValueEquals(other.Arn)
            && Category.ValueEquals(other.Category)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Description.ValueEquals(other.Description)
            && ElementalInferenceSettings.ValueEquals(other.ElementalInferenceSettings)
            && HopDestinations.ValueEquals(other.HopDestinations)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && Name.ValueEquals(other.Name)
            && Priority.ValueEquals(other.Priority)
            && Queue.ValueEquals(other.Queue)
            && Settings.ValueEquals(other.Settings)
            && StatusUpdateInterval.ValueEquals(other.StatusUpdateInterval)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccelerationSettings);
        hash.AddValue(Arn);
        hash.AddValue(Category);
        hash.AddValue(CreatedAt);
        hash.AddValue(Description);
        hash.AddValue(ElementalInferenceSettings);
        hash.AddValue(HopDestinations);
        hash.AddValue(LastUpdated);
        hash.AddValue(Name);
        hash.AddValue(Priority);
        hash.AddValue(Queue);
        hash.AddValue(Settings);
        hash.AddValue(StatusUpdateInterval);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
