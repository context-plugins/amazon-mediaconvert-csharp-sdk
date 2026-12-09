using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// 'With AV1 outputs, for rate control mode, MediaConvert supports quality-defined variable bitrate (QVBR) and constant bitrate (CBR). You can''t use VBR.'
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RateControlModeAv1Settings>))]
public sealed class RateControlModeAv1Settings : OpenStringEnum<RateControlModeAv1Settings>
{
    private RateControlModeAv1Settings(string value) : base(value)
    {
    }

    public static readonly RateControlModeAv1Settings Cbr = new("CBR");

    public static readonly RateControlModeAv1Settings Qvbr = new("QVBR");

    public TResult Match<TResult>(Func<TResult> onCbr, Func<TResult> onQvbr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cbr => onCbr(),
            _ when this == Qvbr => onQvbr(),
            _ => otherwise(Value)
        };

    public void Match(Action onCbr, Action onQvbr, Action<string> otherwise)
    {
        if (this == Cbr) onCbr();
        else if (this == Qvbr) onQvbr();
        else otherwise(Value);
    }
}
