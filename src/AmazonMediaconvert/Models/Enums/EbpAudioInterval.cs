using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to VIDEO_AND_FIXED_INTERVALS, audio EBP markers will be added to partitions 3 and 4. The interval between these additional markers will be fixed, and will be slightly shorter than the video EBP marker interval. When set to VIDEO_INTERVAL, these additional markers will not be inserted. Only applicable when EBP segmentation markers are is selected (segmentationMarkers is EBP or EBP_LEGACY).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EbpAudioInterval>))]
public sealed class EbpAudioInterval : OpenStringEnum<EbpAudioInterval>
{
    private EbpAudioInterval(string value) : base(value)
    {
    }

    public static readonly EbpAudioInterval VideoAndFixedIntervals = new("VIDEO_AND_FIXED_INTERVALS");

    public static readonly EbpAudioInterval VideoInterval = new("VIDEO_INTERVAL");

    public TResult Match<TResult>(Func<TResult> onVideoAndFixedIntervals,
        Func<TResult> onVideoInterval,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VideoAndFixedIntervals => onVideoAndFixedIntervals(),
            _ when this == VideoInterval => onVideoInterval(),
            _ => otherwise(Value)
        };

    public void Match(Action onVideoAndFixedIntervals, Action onVideoInterval, Action<string> otherwise)
    {
        if (this == VideoAndFixedIntervals) onVideoAndFixedIntervals();
        else if (this == VideoInterval) onVideoInterval();
        else otherwise(Value);
    }
}
