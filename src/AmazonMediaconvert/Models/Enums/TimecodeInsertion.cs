using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Applies only to H.264, H.265, MPEG2, and ProRes outputs. Only enable Timecode insertion when the input frame rate is identical to the output frame rate. To include timecodes in this output, set Timecode insertion to PIC_TIMING_SEI. To leave them out, set it to DISABLED. Default is DISABLED. When the service inserts timecodes in an output, by default, it uses any embedded timecodes from the input. If none are present, the service will set the timecode for the first output frame to zero. To change this default behavior, adjust the settings under Timecode configuration. In the console, these sett
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimecodeInsertion>))]
public sealed class TimecodeInsertion : OpenStringEnum<TimecodeInsertion>
{
    private TimecodeInsertion(string value) : base(value)
    {
    }

    public static readonly TimecodeInsertion Disabled = new("DISABLED");

    public static readonly TimecodeInsertion PicTimingSei = new("PIC_TIMING_SEI");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onPicTimingSei,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == PicTimingSei => onPicTimingSei(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onPicTimingSei, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == PicTimingSei) onPicTimingSei();
        else otherwise(Value);
    }
}
