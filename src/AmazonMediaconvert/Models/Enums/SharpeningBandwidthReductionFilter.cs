using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optionally specify the level of sharpening to apply when you use the Bandwidth reduction filter. Sharpening adds contrast to the edges of your video content and can reduce softness. Keep the default value Off to apply no sharpening. Set Sharpening strength to Low to apply a minimal amount of sharpening, or High to apply a maximum amount of sharpening.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SharpeningBandwidthReductionFilter>))]
public sealed class SharpeningBandwidthReductionFilter : OpenStringEnum<SharpeningBandwidthReductionFilter>
{
    private SharpeningBandwidthReductionFilter(string value) : base(value)
    {
    }

    public static readonly SharpeningBandwidthReductionFilter Low = new("LOW");

    public static readonly SharpeningBandwidthReductionFilter Medium = new("MEDIUM");

    public static readonly SharpeningBandwidthReductionFilter High = new("HIGH");

    public static readonly SharpeningBandwidthReductionFilter Off = new("OFF");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onOff,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Off => onOff(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMedium, Action onHigh, Action onOff, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Off) onOff();
        else otherwise(Value);
    }
}
