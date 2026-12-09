using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Initial state of the queue. If you create a paused queue, then jobs in that queue won't begin.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusQueues2017829Request>))]
public sealed class StatusQueues2017829Request : OpenStringEnum<StatusQueues2017829Request>
{
    private StatusQueues2017829Request(string value) : base(value)
    {
    }

    public static readonly StatusQueues2017829Request Active = new("ACTIVE");

    public static readonly StatusQueues2017829Request Paused = new("PAUSED");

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
