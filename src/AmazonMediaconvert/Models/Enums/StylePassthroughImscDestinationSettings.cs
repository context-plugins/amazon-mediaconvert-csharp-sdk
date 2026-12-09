using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Keep this setting enabled to have MediaConvert use the font style and position information from the captions source in the output. This option is available only when your input captions are IMSC, SMPTE-TT, or TTML. Disable this setting for simplified output captions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StylePassthroughImscDestinationSettings>))]
public sealed class StylePassthroughImscDestinationSettings : OpenStringEnum<StylePassthroughImscDestinationSettings>
{
    private StylePassthroughImscDestinationSettings(string value) : base(value)
    {
    }

    public static readonly StylePassthroughImscDestinationSettings Enabled = new("ENABLED");

    public static readonly StylePassthroughImscDestinationSettings Disabled = new("DISABLED");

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
