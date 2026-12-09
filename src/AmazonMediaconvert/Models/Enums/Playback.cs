using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether your video overlay repeats or plays only once. To repeat your video overlay on a loop: Keep the default value, Repeat. Your overlay will repeat for the duration of the base input video. To playback your video overlay only once: Choose Once. With either option, you can end playback at a time that you specify by entering a value for End timecode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Playback>))]
public sealed class Playback : OpenStringEnum<Playback>
{
    private Playback(string value) : base(value)
    {
    }

    public static readonly Playback Once = new("ONCE");

    public static readonly Playback Repeat = new("REPEAT");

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
