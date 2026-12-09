using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to CBR, inserts null packets into transport stream to fill specified bitrate. When set to VBR, the bitrate setting acts as the maximum bitrate, but the output will not be padded up to that bitrate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RateMode>))]
public sealed class RateMode : OpenStringEnum<RateMode>
{
    private RateMode(string value) : base(value)
    {
    }

    public static readonly RateMode Vbr = new("VBR");

    public static readonly RateMode Cbr = new("CBR");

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
