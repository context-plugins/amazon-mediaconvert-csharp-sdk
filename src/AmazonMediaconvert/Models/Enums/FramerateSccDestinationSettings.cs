using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Set Framerate to make sure that the captions and the video are synchronized in the output. Specify a frame rate that matches the frame rate of the associated video. If the video frame rate is 29.97, choose 29.97 dropframe only if the video has video_insertion=true and drop_frame_timecode=true; otherwise, choose 29.97 non-dropframe.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FramerateSccDestinationSettings>))]
public sealed class FramerateSccDestinationSettings : OpenStringEnum<FramerateSccDestinationSettings>
{
    private FramerateSccDestinationSettings(string value) : base(value)
    {
    }

    public static readonly FramerateSccDestinationSettings Framerate2397 = new("FRAMERATE_23_97");

    public static readonly FramerateSccDestinationSettings Framerate24 = new("FRAMERATE_24");

    public static readonly FramerateSccDestinationSettings Framerate25 = new("FRAMERATE_25");

    public static readonly FramerateSccDestinationSettings Framerate2997Dropframe = new("FRAMERATE_29_97_DROPFRAME");

    public static readonly FramerateSccDestinationSettings Framerate2997NonDropframe = new(
        "FRAMERATE_29_97_NON_DROPFRAME");

    public TResult Match<TResult>(Func<TResult> onFramerate2397,
        Func<TResult> onFramerate24,
        Func<TResult> onFramerate25,
        Func<TResult> onFramerate2997Dropframe,
        Func<TResult> onFramerate2997NonDropframe,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Framerate2397 => onFramerate2397(),
            _ when this == Framerate24 => onFramerate24(),
            _ when this == Framerate25 => onFramerate25(),
            _ when this == Framerate2997Dropframe => onFramerate2997Dropframe(),
            _ when this == Framerate2997NonDropframe => onFramerate2997NonDropframe(),
            _ => otherwise(Value)
        };

    public void Match(Action onFramerate2397,
        Action onFramerate24,
        Action onFramerate25,
        Action onFramerate2997Dropframe,
        Action onFramerate2997NonDropframe,
        Action<string> otherwise)
    {
        if (this == Framerate2397) onFramerate2397();
        else if (this == Framerate24) onFramerate24();
        else if (this == Framerate25) onFramerate25();
        else if (this == Framerate2997Dropframe) onFramerate2997Dropframe();
        else if (this == Framerate2997NonDropframe) onFramerate2997NonDropframe();
        else otherwise(Value);
    }
}
