using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the strength of the Bandwidth reduction filter. For most workflows, we recommend that you choose Auto to reduce the bandwidth of your output with little to no perceptual decrease in video quality. For high quality and high bitrate outputs, choose Low. For the most bandwidth reduction, choose High. We recommend that you choose High for low bitrate outputs. Note that High may incur a slight increase in the softness of your output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Strength>))]
public sealed class Strength : OpenStringEnum<Strength>
{
    private Strength(string value) : base(value)
    {
    }

    public static readonly Strength Low = new("LOW");

    public static readonly Strength Medium = new("MEDIUM");

    public static readonly Strength High = new("HIGH");

    public static readonly Strength Auto = new("AUTO");

    public static readonly Strength Off = new("OFF");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onAuto,
        Func<TResult> onOff,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Auto => onAuto(),
            _ when this == Off => onOff(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow,
        Action onMedium,
        Action onHigh,
        Action onAuto,
        Action onOff,
        Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Auto) onAuto();
        else if (this == Off) onOff();
        else otherwise(Value);
    }
}
