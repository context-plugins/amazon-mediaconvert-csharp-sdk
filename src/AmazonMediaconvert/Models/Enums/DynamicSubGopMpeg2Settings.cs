using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose Adaptive to improve subjective video quality for high-motion content. This will cause the service to use fewer B-frames (which infer information based on other frames) for high-motion portions of the video and more B-frames for low-motion portions. The maximum number of B-frames is limited by the value you provide for the setting B frames between reference frames.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DynamicSubGopMpeg2Settings>))]
public sealed class DynamicSubGopMpeg2Settings : OpenStringEnum<DynamicSubGopMpeg2Settings>
{
    private DynamicSubGopMpeg2Settings(string value) : base(value)
    {
    }

    public static readonly DynamicSubGopMpeg2Settings Adaptive = new("ADAPTIVE");

    public static readonly DynamicSubGopMpeg2Settings Static = new("STATIC");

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
