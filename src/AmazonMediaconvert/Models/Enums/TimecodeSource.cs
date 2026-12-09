using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this Timecode source setting, located under the input settings, to specify how the service counts input video frames. This input frame count affects only the behavior of features that apply to a single input at a time, such as input clipping and synchronizing some captions formats. Choose Embedded to use the timecodes in your input video. Choose Start at zero to start the first frame at zero. Choose Specified start to start the first frame at the timecode that you specify in the setting Start timecode. If you don't specify a value for Timecode source, the service will use Embedded by defau
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimecodeSource>))]
public sealed class TimecodeSource : OpenStringEnum<TimecodeSource>
{
    private TimecodeSource(string value) : base(value)
    {
    }

    public static readonly TimecodeSource Embedded = new("EMBEDDED");

    public static readonly TimecodeSource Zerobased = new("ZEROBASED");

    public static readonly TimecodeSource Specifiedstart = new("SPECIFIEDSTART");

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
