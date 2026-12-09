using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Includes or excludes EXT-X-PROGRAM-DATE-TIME tag in .m3u8 manifest files. The value is calculated as follows: either the program date and time are initialized using the input timecode source, or the time is initialized using the input timecode source and the date is initialized using the timestamp_offset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProgramDateTime>))]
public sealed class ProgramDateTime : OpenStringEnum<ProgramDateTime>
{
    private ProgramDateTime(string value) : base(value)
    {
    }

    public static readonly ProgramDateTime Include = new("INCLUDE");

    public static readonly ProgramDateTime Exclude = new("EXCLUDE");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onExclude, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Exclude => onExclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onExclude, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Exclude) onExclude();
        else otherwise(Value);
    }
}
