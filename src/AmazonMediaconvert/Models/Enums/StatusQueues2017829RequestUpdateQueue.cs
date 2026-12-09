using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Pause or activate a queue by changing its status between ACTIVE and PAUSED. If you pause a queue, jobs in that queue won't begin. Jobs that are running when you pause the queue continue to run until they finish or result in an error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusQueues2017829RequestUpdateQueue>))]
public sealed class StatusQueues2017829RequestUpdateQueue : OpenStringEnum<StatusQueues2017829RequestUpdateQueue>
{
    private StatusQueues2017829RequestUpdateQueue(string value) : base(value)
    {
    }

    public static readonly StatusQueues2017829RequestUpdateQueue Active = new("ACTIVE");

    public static readonly StatusQueues2017829RequestUpdateQueue Paused = new("PAUSED");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onPaused, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Paused => onPaused(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onPaused, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Paused) onPaused();
        else otherwise(Value);
    }
}
