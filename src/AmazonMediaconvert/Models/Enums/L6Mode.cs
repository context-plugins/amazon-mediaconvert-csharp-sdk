using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Dolby Vision Mode to choose how the service will handle Dolby Vision MaxCLL and MaxFALL properies.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<L6Mode>))]
public sealed class L6Mode : OpenStringEnum<L6Mode>
{
    private L6Mode(string value) : base(value)
    {
    }

    public static readonly L6Mode Passthrough = new("PASSTHROUGH");

    public static readonly L6Mode Recalculate = new("RECALCULATE");

    public static readonly L6Mode Specify = new("SPECIFY");

    public TResult Match<TResult>(Func<TResult> onPassthrough,
        Func<TResult> onRecalculate,
        Func<TResult> onSpecify,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passthrough => onPassthrough(),
            _ when this == Recalculate => onRecalculate(),
            _ when this == Specify => onSpecify(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassthrough, Action onRecalculate, Action onSpecify, Action<string> otherwise)
    {
        if (this == Passthrough) onPassthrough();
        else if (this == Recalculate) onRecalculate();
        else if (this == Specify) onSpecify();
        else otherwise(Value);
    }
}
