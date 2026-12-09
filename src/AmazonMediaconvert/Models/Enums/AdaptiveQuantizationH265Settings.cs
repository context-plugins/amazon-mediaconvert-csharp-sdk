using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you set Adaptive Quantization to Auto, or leave blank, MediaConvert automatically applies quantization to improve the video quality of your output. Set Adaptive Quantization to Low, Medium, High, Higher, or Max to manually control the strength of the quantization filter. When you do, you can specify a value for Spatial Adaptive Quantization, Temporal Adaptive Quantization, and Flicker Adaptive Quantization, to further control the quantization filter. Set Adaptive Quantization to Off to apply no quantization to your output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdaptiveQuantizationH265Settings>))]
public sealed class AdaptiveQuantizationH265Settings : OpenStringEnum<AdaptiveQuantizationH265Settings>
{
    private AdaptiveQuantizationH265Settings(string value) : base(value)
    {
    }

    public static readonly AdaptiveQuantizationH265Settings Off = new("OFF");

    public static readonly AdaptiveQuantizationH265Settings Low = new("LOW");

    public static readonly AdaptiveQuantizationH265Settings Medium = new("MEDIUM");

    public static readonly AdaptiveQuantizationH265Settings High = new("HIGH");

    public static readonly AdaptiveQuantizationH265Settings Higher = new("HIGHER");

    public static readonly AdaptiveQuantizationH265Settings Max = new("MAX");

    public static readonly AdaptiveQuantizationH265Settings Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onHigher,
        Func<TResult> onMax,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Higher => onHigher(),
            _ when this == Max => onMax(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff,
        Action onLow,
        Action onMedium,
        Action onHigh,
        Action onHigher,
        Action onMax,
        Action onAuto,
        Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Higher) onHigher();
        else if (this == Max) onMax();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
