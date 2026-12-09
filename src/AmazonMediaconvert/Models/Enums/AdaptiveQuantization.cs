using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the strength of any adaptive quantization filters that you enable. The value that you choose here applies to Spatial adaptive quantization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdaptiveQuantization>))]
public sealed class AdaptiveQuantization : OpenStringEnum<AdaptiveQuantization>
{
    private AdaptiveQuantization(string value) : base(value)
    {
    }

    public static readonly AdaptiveQuantization Off = new("OFF");

    public static readonly AdaptiveQuantization Low = new("LOW");

    public static readonly AdaptiveQuantization Medium = new("MEDIUM");

    public static readonly AdaptiveQuantization High = new("HIGH");

    public static readonly AdaptiveQuantization Higher = new("HIGHER");

    public static readonly AdaptiveQuantization Max = new("MAX");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onHigher,
        Func<TResult> onMax,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Higher => onHigher(),
            _ when this == Max => onMax(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff,
        Action onLow,
        Action onMedium,
        Action onHigh,
        Action onHigher,
        Action onMax,
        Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Higher) onHigher();
        else if (this == Max) onMax();
        else otherwise(Value);
    }
}
