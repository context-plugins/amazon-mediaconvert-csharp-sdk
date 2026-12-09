using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose how MediaConvert determines segment boundaries when you passthrough video to a segmented ABR output (HLS, DASH, or CMAF). This setting applies only to ABR outputs. Keep the default value, Auto, to let MediaConvert choose based on your input: when your input is a segmented HLS or DASH source, MediaConvert reproduces your input's own segment boundaries, with one output segment per input segment; for all other inputs, MediaConvert places boundaries by duration, cutting at the first eligible IDR-frame at or after each configured Segment length or Fragment length target. Choose Duration base
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SegmentationMode>))]
public sealed class SegmentationMode : OpenStringEnum<SegmentationMode>
{
    private SegmentationMode(string value) : base(value)
    {
    }

    public static readonly SegmentationMode Auto = new("AUTO");

    public static readonly SegmentationMode DurationBased = new("DURATION_BASED");

    public static readonly SegmentationMode GopCount = new("GOP_COUNT");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onDurationBased,
        Func<TResult> onGopCount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == DurationBased => onDurationBased(),
            _ when this == GopCount => onGopCount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onDurationBased, Action onGopCount, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == DurationBased) onDurationBased();
        else if (this == GopCount) onGopCount();
        else otherwise(Value);
    }
}
