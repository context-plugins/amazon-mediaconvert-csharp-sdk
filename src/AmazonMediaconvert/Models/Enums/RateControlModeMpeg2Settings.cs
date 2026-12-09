using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Rate control mode to specify whether the bitrate is variable (vbr) or constant (cbr).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RateControlModeMpeg2Settings>))]
public sealed class RateControlModeMpeg2Settings : OpenStringEnum<RateControlModeMpeg2Settings>
{
    private RateControlModeMpeg2Settings(string value) : base(value)
    {
    }

    public static readonly RateControlModeMpeg2Settings Vbr = new("VBR");

    public static readonly RateControlModeMpeg2Settings Cbr = new("CBR");

    public TResult Match<TResult>(Func<TResult> onVbr, Func<TResult> onCbr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vbr => onVbr(),
            _ when this == Cbr => onCbr(),
            _ => otherwise(Value)
        };

    public void Match(Action onVbr, Action onCbr, Action<string> otherwise)
    {
        if (this == Vbr) onVbr();
        else if (this == Cbr) onCbr();
        else otherwise(Value);
    }
}
