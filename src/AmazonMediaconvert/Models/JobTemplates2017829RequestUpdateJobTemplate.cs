using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record JobTemplates2017829RequestUpdateJobTemplate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccelerationSettings")]
    public AccelerationSettings? AccelerationSettings { get; init; }

    /// <summary>
    /// The new category for the job template, if you are changing it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Category")]
    public string? Category { get; init; }

    /// <summary>
    /// The new description for the job template, if you are changing it.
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
    /// Specify the relative priority for this job. In any given queue, the service begins processing the job with the highest value first. When more than one job has the same priority, the service begins processing the job that you submitted first. If you don't specify a priority, the service uses the default value 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// The new queue for the job template, if you are changing it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Queue")]
    public string? Queue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Settings")]
    public JobTemplateSettings? Settings { get; init; }

    /// <summary>
    /// Specify how often MediaConvert sends STATUS_UPDATE events to Amazon CloudWatch Events. Set the interval, in seconds, between status updates. MediaConvert sends an update at this interval from the time the service begins processing your job to the time it completes the transcode or encounters an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusUpdateInterval")]
    public StatusUpdateInterval? StatusUpdateInterval { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobTemplates2017829RequestUpdateJobTemplate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccelerationSettings.ValueEquals(other.AccelerationSettings)
            && Category.ValueEquals(other.Category)
            && Description.ValueEquals(other.Description)
            && ElementalInferenceSettings.ValueEquals(other.ElementalInferenceSettings)
            && HopDestinations.ValueEquals(other.HopDestinations)
            && Priority.ValueEquals(other.Priority)
            && Queue.ValueEquals(other.Queue)
            && Settings.ValueEquals(other.Settings)
            && StatusUpdateInterval.ValueEquals(other.StatusUpdateInterval)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccelerationSettings);
        hash.AddValue(Category);
        hash.AddValue(Description);
        hash.AddValue(ElementalInferenceSettings);
        hash.AddValue(HopDestinations);
        hash.AddValue(Priority);
        hash.AddValue(Queue);
        hash.AddValue(Settings);
        hash.AddValue(StatusUpdateInterval);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
