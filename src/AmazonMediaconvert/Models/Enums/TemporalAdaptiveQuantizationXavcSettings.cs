using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The best way to set up adaptive quantization is to keep the default value, Auto, for the setting Adaptive quantization. When you do so, MediaConvert automatically applies the best types of quantization for your video content. Include this setting in your JSON job specification only when you choose to change the default value for Adaptive quantization. For this setting, keep the default value, Enabled, to adjust quantization within each frame based on temporal variation of content complexity. When you enable this feature, the encoder uses fewer bits on areas of the frame that aren't moving and
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemporalAdaptiveQuantizationXavcSettings>))]
public sealed class TemporalAdaptiveQuantizationXavcSettings : OpenStringEnum<TemporalAdaptiveQuantizationXavcSettings>
{
    private TemporalAdaptiveQuantizationXavcSettings(string value) : base(value)
    {
    }

    public static readonly TemporalAdaptiveQuantizationXavcSettings Disabled = new("DISABLED");

    public static readonly TemporalAdaptiveQuantizationXavcSettings Enabled = new("ENABLED");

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
