using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how MediaConvert writes style information in your output WebVTT captions. To use the available style, color, and position information from your input captions: Choose Enabled. MediaConvert uses default settings when style and position information is missing from your input captions. To recreate the input captions exactly: Choose Strict. MediaConvert automatically applies timing adjustments, including adjustments for frame rate conversion, ad avails, and input clipping. Your input captions format must be WebVTT. To ignore the style and position information from your input captions and u
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StylePassthroughWebvttDestinationSettings>))]
public sealed class StylePassthroughWebvttDestinationSettings : OpenStringEnum<StylePassthroughWebvttDestinationSettings>
{
    private StylePassthroughWebvttDestinationSettings(string value) : base(value)
    {
    }

    public static readonly StylePassthroughWebvttDestinationSettings Enabled = new("ENABLED");

    public static readonly StylePassthroughWebvttDestinationSettings Disabled = new("DISABLED");

    public static readonly StylePassthroughWebvttDestinationSettings Strict = new("STRICT");

    public static readonly StylePassthroughWebvttDestinationSettings Merge = new("MERGE");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onStrict,
        Func<TResult> onMerge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Strict => onStrict(),
            _ when this == Merge => onMerge(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action onStrict, Action onMerge, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Strict) onStrict();
        else if (this == Merge) onMerge();
        else otherwise(Value);
    }
}
