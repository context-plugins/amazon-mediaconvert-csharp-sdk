using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optionally choose a Billing tags source that AWS Billing and Cost Management will use to display tags for individual output costs on any billing report that you set up. Leave blank to use the default value, Job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingTagsSourceJobs2017829Request>))]
public sealed class BillingTagsSourceJobs2017829Request : OpenStringEnum<BillingTagsSourceJobs2017829Request>
{
    private BillingTagsSourceJobs2017829Request(string value) : base(value)
    {
    }

    public static readonly BillingTagsSourceJobs2017829Request Queue = new("QUEUE");

    public static readonly BillingTagsSourceJobs2017829Request Preset = new("PRESET");

    public static readonly BillingTagsSourceJobs2017829Request JobTemplate = new("JOB_TEMPLATE");

    public static readonly BillingTagsSourceJobs2017829Request Job = new("JOB");

    public TResult Match<TResult>(Func<TResult> onQueue,
        Func<TResult> onPreset,
        Func<TResult> onJobTemplate,
        Func<TResult> onJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queue => onQueue(),
            _ when this == Preset => onPreset(),
            _ when this == JobTemplate => onJobTemplate(),
            _ when this == Job => onJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueue, Action onPreset, Action onJobTemplate, Action onJob, Action<string> otherwise)
    {
        if (this == Queue) onQueue();
        else if (this == Preset) onPreset();
        else if (this == JobTemplate) onJobTemplate();
        else if (this == Job) onJob();
        else otherwise(Value);
    }
}
