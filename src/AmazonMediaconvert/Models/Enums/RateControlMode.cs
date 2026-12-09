using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the AAC rate control mode. For a constant bitrate: Choose CBR. Your AAC output bitrate will be equal to the value that you choose for Bitrate. For a variable bitrate: Choose VBR. Your AAC output bitrate will vary according to your audio content and the value that you choose for Bitrate quality.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RateControlMode>))]
public sealed class RateControlMode : OpenStringEnum<RateControlMode>
{
    private RateControlMode(string value) : base(value)
    {
    }

    public static readonly RateControlMode Cbr = new("CBR");

    public static readonly RateControlMode Vbr = new("VBR");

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
