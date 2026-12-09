using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the method that you want MediaConvert to use when increasing or decreasing your video's frame rate. For numerically simple conversions, such as 60 fps to 30 fps: We recommend that you keep the default value, Drop duplicate. For numerically complex conversions, to avoid stutter: Choose Interpolate. This results in a smooth picture, but might introduce undesirable video artifacts. For complex frame rate conversions, especially if your source video has already been converted from its original cadence: Choose FrameFormer to do motion-compensated interpolation. FrameFormer uses the best conv
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FramerateConversionAlgorithm>))]
public sealed class FramerateConversionAlgorithm : OpenStringEnum<FramerateConversionAlgorithm>
{
    private FramerateConversionAlgorithm(string value) : base(value)
    {
    }

    public static readonly FramerateConversionAlgorithm DuplicateDrop = new("DUPLICATE_DROP");

    public static readonly FramerateConversionAlgorithm Interpolate = new("INTERPOLATE");

    public static readonly FramerateConversionAlgorithm Frameformer = new("FRAMEFORMER");

    public static readonly FramerateConversionAlgorithm MaintainFrameCount = new("MAINTAIN_FRAME_COUNT");

    public TResult Match<TResult>(Func<TResult> onDuplicateDrop,
        Func<TResult> onInterpolate,
        Func<TResult> onFrameformer,
        Func<TResult> onMaintainFrameCount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DuplicateDrop => onDuplicateDrop(),
            _ when this == Interpolate => onInterpolate(),
            _ when this == Frameformer => onFrameformer(),
            _ when this == MaintainFrameCount => onMaintainFrameCount(),
            _ => otherwise(Value)
        };

    public void Match(Action onDuplicateDrop,
        Action onInterpolate,
        Action onFrameformer,
        Action onMaintainFrameCount,
        Action<string> otherwise)
    {
        if (this == DuplicateDrop) onDuplicateDrop();
        else if (this == Interpolate) onInterpolate();
        else if (this == Frameformer) onFrameformer();
        else if (this == MaintainFrameCount) onMaintainFrameCount();
        else otherwise(Value);
    }
}
