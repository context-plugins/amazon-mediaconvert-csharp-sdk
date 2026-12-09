using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the strength of any adaptive quantization filters that you enable. The value that you choose here applies to the following settings: Spatial adaptive quantization, and Temporal adaptive quantization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdaptiveQuantizationMpeg2Settings>))]
public sealed class AdaptiveQuantizationMpeg2Settings : OpenStringEnum<AdaptiveQuantizationMpeg2Settings>
{
    private AdaptiveQuantizationMpeg2Settings(string value) : base(value)
    {
    }

    public static readonly AdaptiveQuantizationMpeg2Settings Off = new("OFF");

    public static readonly AdaptiveQuantizationMpeg2Settings Low = new("LOW");

    public static readonly AdaptiveQuantizationMpeg2Settings Medium = new("MEDIUM");

    public static readonly AdaptiveQuantizationMpeg2Settings High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
