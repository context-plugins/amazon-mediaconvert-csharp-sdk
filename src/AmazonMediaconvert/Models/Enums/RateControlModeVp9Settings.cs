using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// With the VP9 codec, you can use only the variable bitrate (VBR) rate control mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RateControlModeVp9Settings>))]
public sealed class RateControlModeVp9Settings : OpenStringEnum<RateControlModeVp9Settings>
{
    private RateControlModeVp9Settings(string value) : base(value)
    {
    }

    public static readonly RateControlModeVp9Settings Vbr = new("VBR");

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
