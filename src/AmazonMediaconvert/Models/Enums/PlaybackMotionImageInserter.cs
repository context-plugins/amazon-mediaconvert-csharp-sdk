using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether your motion graphic overlay repeats on a loop or plays only once.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlaybackMotionImageInserter>))]
public sealed class PlaybackMotionImageInserter : OpenStringEnum<PlaybackMotionImageInserter>
{
    private PlaybackMotionImageInserter(string value) : base(value)
    {
    }

    public static readonly PlaybackMotionImageInserter Once = new("ONCE");

    public static readonly PlaybackMotionImageInserter Repeat = new("REPEAT");

    public TResult Match<TResult>(Func<TResult> onOnce, Func<TResult> onRepeat, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Once => onOnce(),
            _ when this == Repeat => onRepeat(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnce, Action onRepeat, Action<string> otherwise)
    {
        if (this == Once) onOnce();
        else if (this == Repeat) onRepeat();
        else otherwise(Value);
    }
}
