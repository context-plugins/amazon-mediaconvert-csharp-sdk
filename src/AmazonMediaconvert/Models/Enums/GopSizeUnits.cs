using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how the transcoder determines GOP size for this output. We recommend that you have the transcoder automatically choose this value for you based on characteristics of your input video. To enable this automatic behavior, choose Auto and and leave GOP size blank. By default, if you don't specify GOP mode control, MediaConvert will use automatic behavior. If your output group specifies HLS, DASH, or CMAF, set GOP mode control to Auto and leave GOP size blank in each output in your output group. To explicitly specify the GOP length, choose Specified, frames or Specified, seconds and then pr
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GopSizeUnits>))]
public sealed class GopSizeUnits : OpenStringEnum<GopSizeUnits>
{
    private GopSizeUnits(string value) : base(value)
    {
    }

    public static readonly GopSizeUnits Frames = new("FRAMES");

    public static readonly GopSizeUnits Seconds = new("SECONDS");

    public static readonly GopSizeUnits Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onFrames,
        Func<TResult> onSeconds,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Frames => onFrames(),
            _ when this == Seconds => onSeconds(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onFrames, Action onSeconds, Action onAuto, Action<string> otherwise)
    {
        if (this == Frames) onFrames();
        else if (this == Seconds) onSeconds();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
