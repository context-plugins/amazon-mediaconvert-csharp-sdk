using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you do frame rate conversion from 23.976 frames per second (fps) to 29.97 fps, and your output scan type is interlaced, you can optionally enable hard or soft telecine to create a smoother picture. Hard telecine produces a 29.97i output. Soft telecine produces an output with a 23.976 output that signals to the video player device to do the conversion during play back. When you keep the default value, None, MediaConvert does a standard frame rate conversion to 29.97 without doing anything with the field polarity to create a smoother picture.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TelecineSoft>))]
public sealed class TelecineSoft : OpenStringEnum<TelecineSoft>
{
    private TelecineSoft(string value) : base(value)
    {
    }

    public static readonly TelecineSoft None = new("NONE");

    public static readonly TelecineSoft Soft = new("SOFT");

    public static readonly TelecineSoft Hard = new("HARD");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onSoft,
        Func<TResult> onHard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Soft => onSoft(),
            _ when this == Hard => onHard(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onSoft, Action onHard, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Soft) onSoft();
        else if (this == Hard) onHard();
        else otherwise(Value);
    }
}
