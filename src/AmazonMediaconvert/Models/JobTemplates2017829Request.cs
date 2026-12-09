using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record JobTemplates2017829Request
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccelerationSettings")]
    public AccelerationSettings? AccelerationSettings { get; init; }

    /// <summary>
    /// Optional. A category for the job template you are creating
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Category")]
    public string? Category { get; init; }

    /// <summary>
    /// Optional. A description of the job template you are creating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElementalInferenceSettings")]
    public ElementalInferenceSettings? ElementalInferenceSettings { get; init; }

    /// <summary>
    /// Optional. Use queue hopping to avoid overly long waits in the backlog of the queue that you submit your job to. Specify an alternate queue and the maximum time that your job will wait in the initial queue before hopping. For more information about this feature, see the AWS Elemental MediaConvert User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HopDestinations")]
    public IReadOnlyList<HopDestination>? HopDestinations { get; init; }

    /// <summary>
    /// The name of the job template you are creating.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify the relative priority for this job. In any given queue, the service begins processing the job with the highest value first. When more than one job has the same priority, the service begins processing the job that you submitted first. If you don't specify a priority, the service uses the default value 0.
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

    public virtual bool Equals(JobTemplates2017829Request? other)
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
            && Name.ValueEquals(other.Name)
            && Priority.ValueEquals(other.Priority)
            && Queue.ValueEquals(other.Queue)
            && Settings.ValueEquals(other.Settings)
            && StatusUpdateInterval.ValueEquals(other.StatusUpdateInterval)
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(Name);
        hash.AddValue(Priority);
        hash.AddValue(Queue);
        hash.AddValue(Settings);
        hash.AddValue(StatusUpdateInterval);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
