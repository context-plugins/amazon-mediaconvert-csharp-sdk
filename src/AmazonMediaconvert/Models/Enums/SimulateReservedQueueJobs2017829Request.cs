using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Enable this setting when you run a test job to estimate how many reserved transcoding slots (RTS) you need. When this is enabled, MediaConvert runs your job from an on-demand queue with similar performance to what you will see with one RTS in a reserved queue. This setting is disabled by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SimulateReservedQueueJobs2017829Request>))]
public sealed class SimulateReservedQueueJobs2017829Request : OpenStringEnum<SimulateReservedQueueJobs2017829Request>
{
    private SimulateReservedQueueJobs2017829Request(string value) : base(value)
    {
    }

    public static readonly SimulateReservedQueueJobs2017829Request Disabled = new("DISABLED");

    public static readonly SimulateReservedQueueJobs2017829Request Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
