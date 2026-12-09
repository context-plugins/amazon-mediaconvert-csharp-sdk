using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Level to set the MPEG-2 level for the video output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecLevelMpeg2Settings>))]
public sealed class CodecLevelMpeg2Settings : OpenStringEnum<CodecLevelMpeg2Settings>
{
    private CodecLevelMpeg2Settings(string value) : base(value)
    {
    }

    public static readonly CodecLevelMpeg2Settings Auto = new("AUTO");

    public static readonly CodecLevelMpeg2Settings Low = new("LOW");

    public static readonly CodecLevelMpeg2Settings Main = new("MAIN");

    public static readonly CodecLevelMpeg2Settings High1440 = new("HIGH1440");

    public static readonly CodecLevelMpeg2Settings High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onLow,
        Func<TResult> onMain,
        Func<TResult> onHigh1440,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Low => onLow(),
            _ when this == Main => onMain(),
            _ when this == High1440 => onHigh1440(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto,
        Action onLow,
        Action onMain,
        Action onHigh1440,
        Action onHigh,
        Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Low) onLow();
        else if (this == Main) onMain();
        else if (this == High1440) onHigh1440();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
