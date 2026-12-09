using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Post temporal sharpening strength to define the amount of sharpening the transcoder applies to your output. Set Post temporal sharpening strength to Low, Medium, or High to indicate the amount of sharpening.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PostTemporalSharpeningStrength>))]
public sealed class PostTemporalSharpeningStrength : OpenStringEnum<PostTemporalSharpeningStrength>
{
    private PostTemporalSharpeningStrength(string value) : base(value)
    {
    }

    public static readonly PostTemporalSharpeningStrength Low = new("LOW");

    public static readonly PostTemporalSharpeningStrength Medium = new("MEDIUM");

    public static readonly PostTemporalSharpeningStrength High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
