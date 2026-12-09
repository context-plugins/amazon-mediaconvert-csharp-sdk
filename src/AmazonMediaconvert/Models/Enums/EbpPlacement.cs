using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Selects which PIDs to place EBP markers on. They can either be placed only on the video PID, or on both the video PID and all audio PIDs. Only applicable when EBP segmentation markers are is selected (segmentationMarkers is EBP or EBP_LEGACY).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EbpPlacement>))]
public sealed class EbpPlacement : OpenStringEnum<EbpPlacement>
{
    private EbpPlacement(string value) : base(value)
    {
    }

    public static readonly EbpPlacement VideoAndAudioPids = new("VIDEO_AND_AUDIO_PIDS");

    public static readonly EbpPlacement VideoPid = new("VIDEO_PID");

    public TResult Match<TResult>(Func<TResult> onVideoAndAudioPids,
        Func<TResult> onVideoPid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VideoAndAudioPids => onVideoAndAudioPids(),
            _ when this == VideoPid => onVideoPid(),
            _ => otherwise(Value)
        };

    public void Match(Action onVideoAndAudioPids, Action onVideoPid, Action<string> otherwise)
    {
        if (this == VideoAndAudioPids) onVideoAndAudioPids();
        else if (this == VideoPid) onVideoPid();
        else otherwise(Value);
    }
}
