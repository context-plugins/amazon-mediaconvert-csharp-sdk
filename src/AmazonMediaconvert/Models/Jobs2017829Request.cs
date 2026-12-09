using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record Jobs2017829Request
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccelerationSettings")]
    public AccelerationSettings? AccelerationSettings { get; init; }

    /// <summary>
    /// Optionally choose a Billing tags source that AWS Billing and Cost Management will use to display tags for individual output costs on any billing report that you set up. Leave blank to use the default value, Job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingTagsSource")]
    public BillingTagsSourceJobs2017829Request? BillingTagsSource { get; init; }

    /// <summary>
    /// Prevent duplicate jobs from being created and ensure idempotency for your requests. A client request token can be any string that includes up to 64 ASCII characters. If you reuse a client request token within one minute of a successful request, the API returns the job details of the original request instead. For more information see https://docs.aws.amazon.com/mediaconvert/latest/apireference/idempotency.html.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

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
    /// Use Job engine versions to run jobs for your production workflow on one version, while you test and validate the latest version. Job engine versions represent periodically grouped MediaConvert releases with new features, updates, improvements, and fixes. Job engine versions are in a YYYY-MM-DD format. Note that the Job engine version feature is not publicly available at this time. To request access, contact AWS support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobEngineVersion")]
    public string? JobEngineVersion { get; init; }

    /// <summary>
    /// Optional. When you create a job, you can either specify a job template or specify the transcoding settings individually.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobTemplate")]
    public string? JobTemplate { get; init; }

    /// <summary>
    /// Optional. Specify the relative priority for this job. In any given queue, the service begins processing the job with the highest value first. When more than one job has the same priority, the service begins processing the job that you submitted first. If you don't specify a priority, the service uses the default value 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// Optional. When you create a job, you can specify a queue to send it to. If you don't specify, the job will go to the default queue. For more about queues, see the User Guide topic at https://docs.aws.amazon.com/mediaconvert/latest/ug/what-is.html.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Queue")]
    public string? Queue { get; init; }

    /// <summary>
    /// Required. The IAM role you use for creating this job. For details about permissions, see the User Guide topic at the User Guide at https://docs.aws.amazon.com/mediaconvert/latest/ug/iam-role.html.
    /// </summary>
    [JsonPropertyName("Role")]
    public required string Role
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Settings")]
    public required JobSettings Settings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional. Enable this setting when you run a test job to estimate how many reserved transcoding slots (RTS) you need. When this is enabled, MediaConvert runs your job from an on-demand queue with similar performance to what you will see with one RTS in a reserved queue. This setting is disabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SimulateReservedQueue")]
    public SimulateReservedQueueJobs2017829Request? SimulateReservedQueue { get; init; }

    /// <summary>
    /// Optional. Specify how often MediaConvert sends STATUS_UPDATE events to Amazon CloudWatch Events. Set the interval, in seconds, between status updates. MediaConvert sends an update at this interval from the time the service begins processing your job to the time it completes the transcode or encounters an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusUpdateInterval")]
    public StatusUpdateIntervalJobs2017829Request? StatusUpdateInterval { get; init; }

    /// <summary>
    /// Optional. The tags that you want to add to the resource. You can tag resources with a key-value pair or with only a key. Use standard AWS tags on your job for automatic integration with AWS services and for custom integrations and workflows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Optional. User-defined metadata that you want to associate with an MediaConvert job. You specify metadata in key/value pairs. Use only for existing integrations or workflows that rely on job metadata tags. Otherwise, we recommend that you use standard AWS tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserMetadata")]
    public IReadOnlyDictionary<string, string>? UserMetadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Jobs2017829Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccelerationSettings.ValueEquals(other.AccelerationSettings)
            && BillingTagsSource.ValueEquals(other.BillingTagsSource)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && ElementalInferenceSettings.ValueEquals(other.ElementalInferenceSettings)
            && HopDestinations.ValueEquals(other.HopDestinations)
            && JobEngineVersion.ValueEquals(other.JobEngineVersion)
            && JobTemplate.ValueEquals(other.JobTemplate)
            && Priority.ValueEquals(other.Priority)
            && Queue.ValueEquals(other.Queue)
            && Role.ValueEquals(other.Role)
            && Settings.ValueEquals(other.Settings)
            && SimulateReservedQueue.ValueEquals(other.SimulateReservedQueue)
            && StatusUpdateInterval.ValueEquals(other.StatusUpdateInterval)
            && Tags.ValueEquals(other.Tags)
            && UserMetadata.ValueEquals(other.UserMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccelerationSettings);
        hash.AddValue(BillingTagsSource);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(ElementalInferenceSettings);
        hash.AddValue(HopDestinations);
        hash.AddValue(JobEngineVersion);
        hash.AddValue(JobTemplate);
        hash.AddValue(Priority);
        hash.AddValue(Queue);
        hash.AddValue(Role);
        hash.AddValue(Settings);
        hash.AddValue(SimulateReservedQueue);
        hash.AddValue(StatusUpdateInterval);
        hash.AddValue(Tags);
        hash.AddValue(UserMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
