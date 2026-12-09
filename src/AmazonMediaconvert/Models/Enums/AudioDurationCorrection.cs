using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Apply audio timing corrections to help synchronize audio and video in your output. To apply timing corrections, your input must meet the following requirements: * Container: MP4, or MOV, with an accurate time-to-sample (STTS) table. * Audio track: AAC. Choose from the following audio timing correction settings: * Disabled (Default): Apply no correction. * Auto: Recommended for most inputs. MediaConvert analyzes the audio timing in your input and determines which correction setting to use, if needed. * Track: Adjust the duration of each audio frame by a constant amount to align the audio track
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioDurationCorrection>))]
public sealed class AudioDurationCorrection : OpenStringEnum<AudioDurationCorrection>
{
    private AudioDurationCorrection(string value) : base(value)
    {
    }

    public static readonly AudioDurationCorrection Disabled = new("DISABLED");

    public static readonly AudioDurationCorrection Auto = new("AUTO");

    public static readonly AudioDurationCorrection Track = new("TRACK");

    public static readonly AudioDurationCorrection Frame = new("FRAME");

    public static readonly AudioDurationCorrection Force = new("FORCE");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onAuto,
        Func<TResult> onTrack,
        Func<TResult> onFrame,
        Func<TResult> onForce,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Auto => onAuto(),
            _ when this == Track => onTrack(),
            _ when this == Frame => onFrame(),
            _ when this == Force => onForce(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled,
        Action onAuto,
        Action onTrack,
        Action onFrame,
        Action onForce,
        Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Auto) onAuto();
        else if (this == Track) onTrack();
        else if (this == Frame) onFrame();
        else if (this == Force) onForce();
        else otherwise(Value);
    }
}
