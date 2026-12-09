using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Enable this setting to have the encoder reduce I-frame pop. I-frame pop appears as a visual flicker that can arise when the encoder saves bits by copying some macroblocks many times from frame to frame, and then refreshes them at the I-frame. When you enable this setting, the encoder updates these macroblocks slightly more often to smooth out the flicker. This setting is disabled by default. Related setting: In addition to enabling this setting, you must also set adaptiveQuantization to a value other than Off.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlickerAdaptiveQuantizationH265Settings>))]
public sealed class FlickerAdaptiveQuantizationH265Settings : OpenStringEnum<FlickerAdaptiveQuantizationH265Settings>
{
    private FlickerAdaptiveQuantizationH265Settings(string value) : base(value)
    {
    }

    public static readonly FlickerAdaptiveQuantizationH265Settings Disabled = new("DISABLED");

    public static readonly FlickerAdaptiveQuantizationH265Settings Enabled = new("ENABLED");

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
