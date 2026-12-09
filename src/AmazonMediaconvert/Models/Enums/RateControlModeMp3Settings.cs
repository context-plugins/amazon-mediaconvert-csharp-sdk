using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether the service encodes this MP3 audio output with a constant bitrate (CBR) or a variable bitrate (VBR).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RateControlModeMp3Settings>))]
public sealed class RateControlModeMp3Settings : OpenStringEnum<RateControlModeMp3Settings>
{
    private RateControlModeMp3Settings(string value) : base(value)
    {
    }

    public static readonly RateControlModeMp3Settings Cbr = new("CBR");

    public static readonly RateControlModeMp3Settings Vbr = new("VBR");

    public TResult Match<TResult>(Func<TResult> onCbr, Func<TResult> onVbr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cbr => onCbr(),
            _ when this == Vbr => onVbr(),
            _ => otherwise(Value)
        };

    public void Match(Action onCbr, Action onVbr, Action<string> otherwise)
    {
        if (this == Cbr) onCbr();
        else if (this == Vbr) onVbr();
        else otherwise(Value);
    }
}
