using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this setting to specify whether this output has a variable bitrate (VBR), constant bitrate (CBR) or quality-defined variable bitrate (QVBR).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RateControlModeQvbr>))]
public sealed class RateControlModeQvbr : OpenStringEnum<RateControlModeQvbr>
{
    private RateControlModeQvbr(string value) : base(value)
    {
    }

    public static readonly RateControlModeQvbr Vbr = new("VBR");

    public static readonly RateControlModeQvbr Cbr = new("CBR");

    public static readonly RateControlModeQvbr Qvbr = new("QVBR");

    public TResult Match<TResult>(Func<TResult> onVbr,
        Func<TResult> onCbr,
        Func<TResult> onQvbr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vbr => onVbr(),
            _ when this == Cbr => onCbr(),
            _ when this == Qvbr => onQvbr(),
            _ => otherwise(Value)
        };

    public void Match(Action onVbr, Action onCbr, Action onQvbr, Action<string> otherwise)
    {
        if (this == Vbr) onVbr();
        else if (this == Cbr) onCbr();
        else if (this == Qvbr) onQvbr();
        else otherwise(Value);
    }
}
