using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Source to set how timecodes are handled within this job. To make sure that your video, audio, captions, and markers are synchronized and that time-based features, such as image inserter, work correctly, choose the Timecode source option that matches your assets. All timecodes are in a 24-hour format with frame number (HH:MM:SS:FF). * Embedded - Use the timecode that is in the input video. If no embedded timecode is in the source, the service will use Start at 0 instead. * Start at 0 - Set the timecode of the initial frame to 00:00:00:00. * Specified Start - Set the timecode of the initial
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTimecodeConfig>))]
public sealed class SourceTimecodeConfig : OpenStringEnum<SourceTimecodeConfig>
{
    private SourceTimecodeConfig(string value) : base(value)
    {
    }

    public static readonly SourceTimecodeConfig Embedded = new("EMBEDDED");

    public static readonly SourceTimecodeConfig Zerobased = new("ZEROBASED");

    public static readonly SourceTimecodeConfig Specifiedstart = new("SPECIFIEDSTART");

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
