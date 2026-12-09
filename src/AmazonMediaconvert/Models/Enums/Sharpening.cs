using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optionally specify the amount of sharpening to apply when you use the Advanced input filter. Sharpening adds contrast to the edges of your video content and can reduce softness. To apply no sharpening: Keep the default value, Off. To apply a minimal amount of sharpening choose Low, or for the maximum choose High.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sharpening>))]
public sealed class Sharpening : OpenStringEnum<Sharpening>
{
    private Sharpening(string value) : base(value)
    {
    }

    public static readonly Sharpening Off = new("OFF");

    public static readonly Sharpening Low = new("LOW");

    public static readonly Sharpening High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onLow,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Low => onLow(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onLow, Action onHigh, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Low) onLow();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
