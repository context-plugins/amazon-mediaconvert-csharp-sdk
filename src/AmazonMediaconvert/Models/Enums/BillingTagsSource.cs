using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The tag type that AWS Billing and Cost Management will use to sort your AWS Elemental MediaConvert costs on any billing report that you set up.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingTagsSource>))]
public sealed class BillingTagsSource : OpenStringEnum<BillingTagsSource>
{
    private BillingTagsSource(string value) : base(value)
    {
    }

    public static readonly BillingTagsSource Queue = new("QUEUE");

    public static readonly BillingTagsSource Preset = new("PRESET");

    public static readonly BillingTagsSource JobTemplate = new("JOB_TEMPLATE");

    public static readonly BillingTagsSource Job = new("JOB");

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
