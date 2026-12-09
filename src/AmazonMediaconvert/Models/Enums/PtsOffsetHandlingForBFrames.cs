using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this setting only when your output video stream has B-frames, which causes the initial presentation time stamp (PTS) to be offset from the initial decode time stamp (DTS). Specify how MediaConvert handles PTS when writing time stamps in output DASH manifests. Choose Match initial PTS when you want MediaConvert to use the initial PTS as the first time stamp in the manifest. Choose Zero-based to have MediaConvert ignore the initial PTS in the video stream and instead write the initial time stamp as zero in the manifest. For outputs that don't have B-frames, the time stamps in your DASH manif
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PtsOffsetHandlingForBFrames>))]
public sealed class PtsOffsetHandlingForBFrames : OpenStringEnum<PtsOffsetHandlingForBFrames>
{
    private PtsOffsetHandlingForBFrames(string value) : base(value)
    {
    }

    public static readonly PtsOffsetHandlingForBFrames ZeroBased = new("ZERO_BASED");

    public static readonly PtsOffsetHandlingForBFrames MatchInitialPts = new("MATCH_INITIAL_PTS");

    public TResult Match<TResult>(Func<TResult> onZeroBased,
        Func<TResult> onMatchInitialPts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ZeroBased => onZeroBased(),
            _ when this == MatchInitialPts => onMatchInitialPts(),
            _ => otherwise(Value)
        };

    public void Match(Action onZeroBased, Action onMatchInitialPts, Action<string> otherwise)
    {
        if (this == ZeroBased) onZeroBased();
        else if (this == MatchInitialPts) onMatchInitialPts();
        else otherwise(Value);
    }
}
