using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the timecode source for your video overlay input clips. To use the timecode present in your video overlay: Choose Embedded. To use a zerobased timecode: Choose Start at 0. To choose a timecode: Choose Specified start. When you do, enter the starting timecode in Start timecode. If you don't specify a value for Timecode source, MediaConvert uses Embedded by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimecodeSourceVideoOverlayInput>))]
public sealed class TimecodeSourceVideoOverlayInput : OpenStringEnum<TimecodeSourceVideoOverlayInput>
{
    private TimecodeSourceVideoOverlayInput(string value) : base(value)
    {
    }

    public static readonly TimecodeSourceVideoOverlayInput Embedded = new("EMBEDDED");

    public static readonly TimecodeSourceVideoOverlayInput Zerobased = new("ZEROBASED");

    public static readonly TimecodeSourceVideoOverlayInput Specifiedstart = new("SPECIFIEDSTART");

    public TResult Match<TResult>(Func<TResult> onEmbedded,
        Func<TResult> onZerobased,
        Func<TResult> onSpecifiedstart,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Embedded => onEmbedded(),
            _ when this == Zerobased => onZerobased(),
            _ when this == Specifiedstart => onSpecifiedstart(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmbedded, Action onZerobased, Action onSpecifiedstart, Action<string> otherwise)
    {
        if (this == Embedded) onEmbedded();
        else if (this == Zerobased) onZerobased();
        else if (this == Specifiedstart) onSpecifiedstart();
        else otherwise(Value);
    }
}
