using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how MediaConvert handles gaps between media segments in your TAMS source. Gaps can occur in live streams due to network issues or other interruptions. Choose from the following options: * Skip gaps - Default. Skip over gaps and join segments together. This creates a continuous output with no blank frames, but may cause timeline discontinuities. * Fill with black - Insert black frames to fill gaps between segments. This maintains timeline continuity but adds black frames where content is missing. * Hold last frame - Repeat the last frame before a gap until the next segment begins. This
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GapHandling>))]
public sealed class GapHandling : OpenStringEnum<GapHandling>
{
    private GapHandling(string value) : base(value)
    {
    }

    public static readonly GapHandling SkipGaps = new("SKIP_GAPS");

    public static readonly GapHandling FillWithBlack = new("FILL_WITH_BLACK");

    public static readonly GapHandling HoldLastFrame = new("HOLD_LAST_FRAME");

    public TResult Match<TResult>(Func<TResult> onSkipGaps,
        Func<TResult> onFillWithBlack,
        Func<TResult> onHoldLastFrame,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SkipGaps => onSkipGaps(),
            _ when this == FillWithBlack => onFillWithBlack(),
            _ when this == HoldLastFrame => onHoldLastFrame(),
            _ => otherwise(Value)
        };

    public void Match(Action onSkipGaps, Action onFillWithBlack, Action onHoldLastFrame, Action<string> otherwise)
    {
        if (this == SkipGaps) onSkipGaps();
        else if (this == FillWithBlack) onFillWithBlack();
        else if (this == HoldLastFrame) onHoldLastFrame();
        else otherwise(Value);
    }
}
