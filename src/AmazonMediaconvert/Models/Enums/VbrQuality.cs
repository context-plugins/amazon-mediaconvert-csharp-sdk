using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the quality of your variable bitrate (VBR) AAC audio. For a list of approximate VBR bitrates, see: https://docs.aws.amazon.com/mediaconvert/latest/ug/aac-support.html#aac_vbr
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VbrQuality>))]
public sealed class VbrQuality : OpenStringEnum<VbrQuality>
{
    private VbrQuality(string value) : base(value)
    {
    }

    public static readonly VbrQuality Low = new("LOW");

    public static readonly VbrQuality MediumLow = new("MEDIUM_LOW");

    public static readonly VbrQuality MediumHigh = new("MEDIUM_HIGH");

    public static readonly VbrQuality High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMediumLow,
        Func<TResult> onMediumHigh,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == MediumLow => onMediumLow(),
            _ when this == MediumHigh => onMediumHigh(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMediumLow, Action onMediumHigh, Action onHigh, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == MediumLow) onMediumLow();
        else if (this == MediumHigh) onMediumHigh();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
