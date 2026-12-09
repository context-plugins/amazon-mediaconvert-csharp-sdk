using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record Job
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccelerationSettings")]
    public AccelerationSettings? AccelerationSettings { get; init; }

    /// <summary>
    /// Describes whether the current job is running with accelerated transcoding. For jobs that have Acceleration (AccelerationMode) set to DISABLED, AccelerationStatus is always NOT_APPLICABLE. For jobs that have Acceleration (AccelerationMode) set to ENABLED or PREFERRED, AccelerationStatus is one of the other states. AccelerationStatus is IN_PROGRESS initially, while the service determines whether the input files and job settings are compatible with accelerated transcoding. If they are, AcclerationStatus is ACCELERATED. If your input files and job settings aren't compatible with accelerated transc
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccelerationStatus")]
    public AccelerationStatus? AccelerationStatus { get; init; }

    /// <summary>
    /// An identifier for this resource that is unique within all of AWS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The tag type that AWS Billing and Cost Management will use to sort your AWS Elemental MediaConvert costs on any billing report that you set up.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingTagsSource")]
    public BillingTagsSource? BillingTagsSource { get; init; }

    /// <summary>
    /// Prevent duplicate jobs from being created and ensure idempotency for your requests. A client request token can be any string that includes up to 64 ASCII characters. If you reuse a client request token within one minute of a successful request, the API returns the job details of the original request instead. For more information see https://docs.aws.amazon.com/mediaconvert/latest/apireference/idempotency.html.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// The time, in Unix epoch format in seconds, when the job got created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// A job's phase can be PROBING, TRANSCODING OR UPLOADING
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentPhase")]
    public CurrentPhase? CurrentPhase { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElementalInferenceConfiguration")]
    public ElementalInferenceConfiguration? ElementalInferenceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElementalInferenceSettings")]
    public ElementalInferenceSettings? ElementalInferenceSettings { get; init; }

    /// <summary>
    /// Error code for the job
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public int? ErrorCode { get; init; }

    /// <summary>
    /// Error message of Job
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Optional list of hop destinations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HopDestinations")]
    public IReadOnlyList<HopDestination>? HopDestinations { get; init; }

    /// <summary>
    /// A portion of the job's ARN, unique within your AWS Elemental MediaConvert resources
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Job engine version that you requested for your job. Valid versions are in a YYYY-MM-DD format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobEngineVersionRequested")]
    public string? JobEngineVersionRequested { get; init; }

    /// <summary>
    /// The Job engine version that your job used. Job engine versions are in a YYYY-MM-DD format. When you request an expired version, the response for this property will be empty. Requests to create jobs with an expired version result in a regular job, as if no specific Job engine version was requested. When you request an invalid version, the response for this property will be empty. Requests to create jobs with an invalid version result in a 400 error message, and no job is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobEngineVersionUsed")]
    public string? JobEngineVersionUsed { get; init; }

    /// <summary>
    /// An estimate of how far your job has progressed. This estimate is shown as a percentage of the total time from when your job leaves its queue to when your output files appear in your output Amazon S3 bucket. AWS Elemental MediaConvert provides jobPercentComplete in CloudWatch STATUS_UPDATE events and in the response to GetJob and ListJobs requests. The jobPercentComplete estimate is reliable for the following input containers: Quicktime, Transport Stream, MP4, and MXF. For some jobs, the service can't provide information about job progress. In those cases, jobPercentComplete returns a null valu
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobPercentComplete")]
    public int? JobPercentComplete { get; init; }

    /// <summary>
    /// The job template that the job is created from, if it is created from a job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobTemplate")]
    public string? JobTemplate { get; init; }

    /// <summary>
    /// Contains information about the most recent share attempt for the job. For more information, see https://docs.aws.amazon.com/mediaconvert/latest/ug/creating-resource-share.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastShareDetails")]
    public string? LastShareDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Messages")]
    public JobMessages? Messages { get; init; }

    /// <summary>
    /// List of output group details
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputGroupDetails")]
    public IReadOnlyList<OutputGroupDetail>? OutputGroupDetails { get; init; }

    /// <summary>
    /// Relative priority on the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// When you create a job, you can specify a queue to send it to. If you don't specify, the job will go to the default queue. For more about queues, see the User Guide topic at https://docs.aws.amazon.com/mediaconvert/latest/ug/what-is.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Queue")]
    public string? Queue { get; init; }

    /// <summary>
    /// The job's queue hopping history.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueTransitions")]
    public IReadOnlyList<QueueTransition>? QueueTransitions { get; init; }

    /// <summary>
    /// The number of times that the service automatically attempted to process your job after encountering an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryCount")]
    public int? RetryCount { get; init; }

    /// <summary>
    /// The IAM role you use for creating this job. For details about permissions, see the User Guide topic at the User Guide at https://docs.aws.amazon.com/mediaconvert/latest/ug/iam-role.html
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
    /// A job's share status can be NOT_SHARED, INITIATED, or SHARED
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShareStatus")]
    public ShareStatus? ShareStatus { get; init; }

    /// <summary>
    /// Enable this setting when you run a test job to estimate how many reserved transcoding slots (RTS) you need. When this is enabled, MediaConvert runs your job from an on-demand queue with similar performance to what you will see with one RTS in a reserved queue. This setting is disabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SimulateReservedQueue")]
    public SimulateReservedQueue? SimulateReservedQueue { get; init; }

    /// <summary>
    /// A job's status can be SUBMITTED, PROGRESSING, COMPLETE, CANCELED, or ERROR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    /// <summary>
    /// Specify how often MediaConvert sends STATUS_UPDATE events to Amazon CloudWatch Events. Set the interval, in seconds, between status updates. MediaConvert sends an update at this interval from the time the service begins processing your job to the time it completes the transcode or encounters an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusUpdateInterval")]
    public StatusUpdateInterval? StatusUpdateInterval { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timing")]
    public Timing? Timing { get; init; }

    /// <summary>
    /// User-defined metadata that you want to associate with an MediaConvert job. You specify metadata in key/value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserMetadata")]
    public IReadOnlyDictionary<string, string>? UserMetadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Contains any warning messages for the job. Use to help identify potential issues with your input, output, or job. For more information, see https://docs.aws.amazon.com/mediaconvert/latest/ug/warning_codes.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Warnings")]
    public IReadOnlyList<WarningGroup>? Warnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Job? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccelerationSettings.ValueEquals(other.AccelerationSettings)
            && AccelerationStatus.ValueEquals(other.AccelerationStatus)
            && Arn.ValueEquals(other.Arn)
            && BillingTagsSource.ValueEquals(other.BillingTagsSource)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CurrentPhase.ValueEquals(other.CurrentPhase)
            && ElementalInferenceConfiguration.ValueEquals(other.ElementalInferenceConfiguration)
            && ElementalInferenceSettings.ValueEquals(other.ElementalInferenceSettings)
            && ErrorCode.ValueEquals(other.ErrorCode)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && HopDestinations.ValueEquals(other.HopDestinations)
            && Id.ValueEquals(other.Id)
            && JobEngineVersionRequested.ValueEquals(other.JobEngineVersionRequested)
            && JobEngineVersionUsed.ValueEquals(other.JobEngineVersionUsed)
            && JobPercentComplete.ValueEquals(other.JobPercentComplete)
            && JobTemplate.ValueEquals(other.JobTemplate)
            && LastShareDetails.ValueEquals(other.LastShareDetails)
            && Messages.ValueEquals(other.Messages)
            && OutputGroupDetails.ValueEquals(other.OutputGroupDetails)
            && Priority.ValueEquals(other.Priority)
            && Queue.ValueEquals(other.Queue)
            && QueueTransitions.ValueEquals(other.QueueTransitions)
            && RetryCount.ValueEquals(other.RetryCount)
            && Role.ValueEquals(other.Role)
            && Settings.ValueEquals(other.Settings)
            && ShareStatus.ValueEquals(other.ShareStatus)
            && SimulateReservedQueue.ValueEquals(other.SimulateReservedQueue)
            && Status.ValueEquals(other.Status)
            && StatusUpdateInterval.ValueEquals(other.StatusUpdateInterval)
            && Timing.ValueEquals(other.Timing)
            && UserMetadata.ValueEquals(other.UserMetadata)
            && Warnings.ValueEquals(other.Warnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccelerationSettings);
        hash.AddValue(AccelerationStatus);
        hash.AddValue(Arn);
        hash.AddValue(BillingTagsSource);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(CreatedAt);
        hash.AddValue(CurrentPhase);
        hash.AddValue(ElementalInferenceConfiguration);
        hash.AddValue(ElementalInferenceSettings);
        hash.AddValue(ErrorCode);
        hash.AddValue(ErrorMessage);
        hash.AddValue(HopDestinations);
        hash.AddValue(Id);
        hash.AddValue(JobEngineVersionRequested);
        hash.AddValue(JobEngineVersionUsed);
        hash.AddValue(JobPercentComplete);
        hash.AddValue(JobTemplate);
        hash.AddValue(LastShareDetails);
        hash.AddValue(Messages);
        hash.AddValue(OutputGroupDetails);
        hash.AddValue(Priority);
        hash.AddValue(Queue);
        hash.AddValue(QueueTransitions);
        hash.AddValue(RetryCount);
        hash.AddValue(Role);
        hash.AddValue(Settings);
        hash.AddValue(ShareStatus);
        hash.AddValue(SimulateReservedQueue);
        hash.AddValue(Status);
        hash.AddValue(StatusUpdateInterval);
        hash.AddValue(Timing);
        hash.AddValue(UserMetadata);
        hash.AddValue(Warnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
