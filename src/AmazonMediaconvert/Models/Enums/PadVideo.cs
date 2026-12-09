using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this setting if your input has video and audio durations that don't align, and your output or player has strict alignment requirements. Examples: Input audio track has a delayed start. Input video track ends before audio ends. When you set Pad video to Black, MediaConvert generates black video frames so that output video and audio durations match. Black video frames are added at the beginning or end, depending on your input. To keep the default behavior and not generate black video, set Pad video to Disabled or leave blank.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PadVideo>))]
public sealed class PadVideo : OpenStringEnum<PadVideo>
{
    private PadVideo(string value) : base(value)
    {
    }

    public static readonly PadVideo Disabled = new("DISABLED");

    public static readonly PadVideo Black = new("BLACK");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onBlack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Black => onBlack(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onBlack, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Black) onBlack();
        else otherwise(Value);
    }
}
