using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Set Caption segment length control to Match video to create caption segments that align with the video segments from the first video output in this output group. For example, if the video segments are 2 seconds long, your WebVTT segments will also be 2 seconds long. Keep the default setting, Large segments to create caption segments that are 300 seconds long.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CaptionSegmentLengthControl>))]
public sealed class CaptionSegmentLengthControl : OpenStringEnum<CaptionSegmentLengthControl>
{
    private CaptionSegmentLengthControl(string value) : base(value)
    {
    }

    public static readonly CaptionSegmentLengthControl LargeSegments = new("LARGE_SEGMENTS");

    public static readonly CaptionSegmentLengthControl MatchVideo = new("MATCH_VIDEO");

    public TResult Match<TResult>(Func<TResult> onLargeSegments,
        Func<TResult> onMatchVideo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LargeSegments => onLargeSegments(),
            _ when this == MatchVideo => onMatchVideo(),
            _ => otherwise(Value)
        };

    public void Match(Action onLargeSegments, Action onMatchVideo, Action<string> otherwise)
    {
        if (this == LargeSegments) onLargeSegments();
        else if (this == MatchVideo) onMatchVideo();
        else otherwise(Value);
    }
}
