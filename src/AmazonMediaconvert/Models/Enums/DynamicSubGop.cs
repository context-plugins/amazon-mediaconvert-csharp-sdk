using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether to allow the number of B-frames in your output GOP structure to vary or not depending on your input video content. To improve the subjective video quality of your output that has high-motion content: Leave blank or keep the default value Adaptive. MediaConvert will use fewer B-frames for high-motion video content than low-motion content. The maximum number of B- frames is limited by the value that you choose for B-frames between reference frames. To use the same number B-frames for all types of content: Choose Static.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DynamicSubGop>))]
public sealed class DynamicSubGop : OpenStringEnum<DynamicSubGop>
{
    private DynamicSubGop(string value) : base(value)
    {
    }

    public static readonly DynamicSubGop Adaptive = new("ADAPTIVE");

    public static readonly DynamicSubGop Static = new("STATIC");

    public TResult Match<TResult>(Func<TResult> onAdaptive, Func<TResult> onStatic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Adaptive => onAdaptive(),
            _ when this == Static => onStatic(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdaptive, Action onStatic, Action<string> otherwise)
    {
        if (this == Adaptive) onAdaptive();
        else if (this == Static) onStatic();
        else otherwise(Value);
    }
}
