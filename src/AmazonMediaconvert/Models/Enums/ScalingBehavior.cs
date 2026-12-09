using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the video Scaling behavior when your output has a different resolution than your input. For more information, see https://docs.aws.amazon.com/mediaconvert/latest/ug/video-scaling.html Select Smart Cropping using Elemental Inference as your scaling behavior to have Elemental Inference automatically crop your video. Smart Crop requires a vertical output aspect ratio (1:1 is the widest aspect ratio supported).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScalingBehavior>))]
public sealed class ScalingBehavior : OpenStringEnum<ScalingBehavior>
{
    private ScalingBehavior(string value) : base(value)
    {
    }

    public static readonly ScalingBehavior Default = new("DEFAULT");

    public static readonly ScalingBehavior StretchToOutput = new("STRETCH_TO_OUTPUT");

    public static readonly ScalingBehavior Fit = new("FIT");

    public static readonly ScalingBehavior FitNoUpscale = new("FIT_NO_UPSCALE");

    public static readonly ScalingBehavior Fill = new("FILL");

    public static readonly ScalingBehavior SmartCrop = new("SMART_CROP");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onStretchToOutput,
        Func<TResult> onFit,
        Func<TResult> onFitNoUpscale,
        Func<TResult> onFill,
        Func<TResult> onSmartCrop,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == StretchToOutput => onStretchToOutput(),
            _ when this == Fit => onFit(),
            _ when this == FitNoUpscale => onFitNoUpscale(),
            _ when this == Fill => onFill(),
            _ when this == SmartCrop => onSmartCrop(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault,
        Action onStretchToOutput,
        Action onFit,
        Action onFitNoUpscale,
        Action onFill,
        Action onSmartCrop,
        Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == StretchToOutput) onStretchToOutput();
        else if (this == Fit) onFit();
        else if (this == FitNoUpscale) onFitNoUpscale();
        else if (this == Fill) onFill();
        else if (this == SmartCrop) onSmartCrop();
        else otherwise(Value);
    }
}
