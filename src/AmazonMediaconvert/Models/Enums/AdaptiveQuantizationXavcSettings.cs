using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Keep the default value, Auto, for this setting to have MediaConvert automatically apply the best types of quantization for your video content. When you want to apply your quantization settings manually, you must set Adaptive quantization to a value other than Auto. Use this setting to specify the strength of any adaptive quantization filters that you enable. If you don't want MediaConvert to do any adaptive quantization in this transcode, set Adaptive quantization to Off. Related settings: The value that you choose here applies to the following settings: Flicker adaptive quantization (flickerA
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdaptiveQuantizationXavcSettings>))]
public sealed class AdaptiveQuantizationXavcSettings : OpenStringEnum<AdaptiveQuantizationXavcSettings>
{
    private AdaptiveQuantizationXavcSettings(string value) : base(value)
    {
    }

    public static readonly AdaptiveQuantizationXavcSettings Off = new("OFF");

    public static readonly AdaptiveQuantizationXavcSettings Auto = new("AUTO");

    public static readonly AdaptiveQuantizationXavcSettings Low = new("LOW");

    public static readonly AdaptiveQuantizationXavcSettings Medium = new("MEDIUM");

    public static readonly AdaptiveQuantizationXavcSettings High = new("HIGH");

    public static readonly AdaptiveQuantizationXavcSettings Higher = new("HIGHER");

    public static readonly AdaptiveQuantizationXavcSettings Max = new("MAX");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onAuto,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onHigher,
        Func<TResult> onMax,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Auto => onAuto(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Higher => onHigher(),
            _ when this == Max => onMax(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff,
        Action onAuto,
        Action onLow,
        Action onMedium,
        Action onHigh,
        Action onHigher,
        Action onMax,
        Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Auto) onAuto();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Higher) onHigher();
        else if (this == Max) onMax();
        else otherwise(Value);
    }
}
