using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// With the VP8 codec, you can use only the variable bitrate (VBR) rate control mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RateControlModeVp8Settings>))]
public sealed class RateControlModeVp8Settings : OpenStringEnum<RateControlModeVp8Settings>
{
    private RateControlModeVp8Settings(string value) : base(value)
    {
    }

    public static readonly RateControlModeVp8Settings Vbr = new("VBR");

    public TResult Match<TResult>(Func<TResult> onVbr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vbr => onVbr(),
            _ => otherwise(Value)
        };

    public void Match(Action onVbr, Action<string> otherwise)
    {
        if (this == Vbr) onVbr();
        else otherwise(Value);
    }
}
