using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Places a PPS header on each encoded picture, even if repeated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RepeatPps>))]
public sealed class RepeatPps : OpenStringEnum<RepeatPps>
{
    private RepeatPps(string value) : base(value)
    {
    }

    public static readonly RepeatPps Disabled = new("DISABLED");

    public static readonly RepeatPps Enabled = new("ENABLED");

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
