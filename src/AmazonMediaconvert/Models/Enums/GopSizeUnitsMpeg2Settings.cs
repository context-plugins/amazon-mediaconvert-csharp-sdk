using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the units for GOP size. If you don't specify a value here, by default the encoder measures GOP size in frames.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GopSizeUnitsMpeg2Settings>))]
public sealed class GopSizeUnitsMpeg2Settings : OpenStringEnum<GopSizeUnitsMpeg2Settings>
{
    private GopSizeUnitsMpeg2Settings(string value) : base(value)
    {
    }

    public static readonly GopSizeUnitsMpeg2Settings Frames = new("FRAMES");

    public static readonly GopSizeUnitsMpeg2Settings Seconds = new("SECONDS");

    public TResult Match<TResult>(Func<TResult> onFrames, Func<TResult> onSeconds, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Frames => onFrames(),
            _ when this == Seconds => onSeconds(),
            _ => otherwise(Value)
        };

    public void Match(Action onFrames, Action onSeconds, Action<string> otherwise)
    {
        if (this == Frames) onFrames();
        else if (this == Seconds) onSeconds();
        else otherwise(Value);
    }
}
