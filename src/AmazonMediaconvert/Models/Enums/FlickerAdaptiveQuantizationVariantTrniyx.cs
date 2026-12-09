using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The best way to set up adaptive quantization is to keep the default value, Auto, for the setting Adaptive quantization. When you do so, MediaConvert automatically applies the best types of quantization for your video content. Include this setting in your JSON job specification only when you choose to change the default value for Adaptive quantization. Enable this setting to have the encoder reduce I-frame pop. I-frame pop appears as a visual flicker that can arise when the encoder saves bits by copying some macroblocks many times from frame to frame, and then refreshes them at the I-frame. Whe
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlickerAdaptiveQuantizationVariantTrniyx>))]
public sealed class FlickerAdaptiveQuantizationVariantTrniyx : OpenStringEnum<FlickerAdaptiveQuantizationVariantTrniyx>
{
    private FlickerAdaptiveQuantizationVariantTrniyx(string value) : base(value)
    {
    }

    public static readonly FlickerAdaptiveQuantizationVariantTrniyx Disabled = new("DISABLED");

    public static readonly FlickerAdaptiveQuantizationVariantTrniyx Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
