using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Set Style passthrough to ENABLED to use the available style, color, and position information from your input captions. MediaConvert uses default settings for any missing style and position information in your input captions. Set Style passthrough to DISABLED, or leave blank, to ignore the style and position information from your input captions and use simplified output captions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StylePassthroughSrtDestinationSettings>))]
public sealed class StylePassthroughSrtDestinationSettings : OpenStringEnum<StylePassthroughSrtDestinationSettings>
{
    private StylePassthroughSrtDestinationSettings(string value) : base(value)
    {
    }

    public static readonly StylePassthroughSrtDestinationSettings Enabled = new("ENABLED");

    public static readonly StylePassthroughSrtDestinationSettings Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
