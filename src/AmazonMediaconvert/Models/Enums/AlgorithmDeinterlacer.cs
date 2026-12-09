using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Only applies when you set Deinterlace mode to Deinterlace or Adaptive. Interpolate produces sharper pictures, while blend produces smoother motion. If your source file includes a ticker, such as a scrolling headline at the bottom of the frame: Choose Interpolate ticker or Blend ticker. To apply field doubling: Choose Linear interpolation. Note that Linear interpolation may introduce video artifacts into your output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AlgorithmDeinterlacer>))]
public sealed class AlgorithmDeinterlacer : OpenStringEnum<AlgorithmDeinterlacer>
{
    private AlgorithmDeinterlacer(string value) : base(value)
    {
    }

    public static readonly AlgorithmDeinterlacer Interpolate = new("INTERPOLATE");

    public static readonly AlgorithmDeinterlacer InterpolateTicker = new("INTERPOLATE_TICKER");

    public static readonly AlgorithmDeinterlacer Blend = new("BLEND");

    public static readonly AlgorithmDeinterlacer BlendTicker = new("BLEND_TICKER");

    public static readonly AlgorithmDeinterlacer LinearInterpolation = new("LINEAR_INTERPOLATION");

    public TResult Match<TResult>(Func<TResult> onInterpolate,
        Func<TResult> onInterpolateTicker,
        Func<TResult> onBlend,
        Func<TResult> onBlendTicker,
        Func<TResult> onLinearInterpolation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interpolate => onInterpolate(),
            _ when this == InterpolateTicker => onInterpolateTicker(),
            _ when this == Blend => onBlend(),
            _ when this == BlendTicker => onBlendTicker(),
            _ when this == LinearInterpolation => onLinearInterpolation(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterpolate,
        Action onInterpolateTicker,
        Action onBlend,
        Action onBlendTicker,
        Action onLinearInterpolation,
        Action<string> otherwise)
    {
        if (this == Interpolate) onInterpolate();
        else if (this == InterpolateTicker) onInterpolateTicker();
        else if (this == Blend) onBlend();
        else if (this == BlendTicker) onBlendTicker();
        else if (this == LinearInterpolation) onLinearInterpolation();
        else otherwise(Value);
    }
}
