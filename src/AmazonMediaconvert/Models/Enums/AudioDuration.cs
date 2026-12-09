using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify this setting only when your output will be consumed by a downstream repackaging workflow that is sensitive to very small duration differences between video and audio. For this situation, choose Match video duration. In all other cases, keep the default value, Default codec duration. When you choose Match video duration, MediaConvert pads the output audio streams with silence or trims them to ensure that the total duration of each audio stream is at least as long as the total duration of the video stream. After padding or trimming, the audio stream duration is no more than one frame lon
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioDuration>))]
public sealed class AudioDuration : OpenStringEnum<AudioDuration>
{
    private AudioDuration(string value) : base(value)
    {
    }

    public static readonly AudioDuration DefaultCodecDuration = new("DEFAULT_CODEC_DURATION");

    public static readonly AudioDuration MatchVideoDuration = new("MATCH_VIDEO_DURATION");

    public TResult Match<TResult>(Func<TResult> onDefaultCodecDuration,
        Func<TResult> onMatchVideoDuration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DefaultCodecDuration => onDefaultCodecDuration(),
            _ when this == MatchVideoDuration => onMatchVideoDuration(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefaultCodecDuration, Action onMatchVideoDuration, Action<string> otherwise)
    {
        if (this == DefaultCodecDuration) onDefaultCodecDuration();
        else if (this == MatchVideoDuration) onMatchVideoDuration();
        else otherwise(Value);
    }
}
