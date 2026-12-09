using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to XDCAM, writes MPEG2 video streams into the QuickTime file using XDCAM fourcc codes. This increases compatibility with Apple editors and players, but may decrease compatibility with other players. Only applicable when the video codec is MPEG2.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mpeg2FourCcControl>))]
public sealed class Mpeg2FourCcControl : OpenStringEnum<Mpeg2FourCcControl>
{
    private Mpeg2FourCcControl(string value) : base(value)
    {
    }

    public static readonly Mpeg2FourCcControl Xdcam = new("XDCAM");

    public static readonly Mpeg2FourCcControl Mpeg = new("MPEG");

    public TResult Match<TResult>(Func<TResult> onXdcam, Func<TResult> onMpeg, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Xdcam => onXdcam(),
            _ when this == Mpeg => onMpeg(),
            _ => otherwise(Value)
        };

    public void Match(Action onXdcam, Action onMpeg, Action<string> otherwise)
    {
        if (this == Xdcam) onXdcam();
        else if (this == Mpeg) onMpeg();
        else otherwise(Value);
    }
}
