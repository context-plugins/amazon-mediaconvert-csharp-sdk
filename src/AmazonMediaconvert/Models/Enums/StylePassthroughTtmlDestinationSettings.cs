using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Pass through style and position information from a TTML-like input source (TTML, IMSC, SMPTE-TT) to the TTML output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StylePassthroughTtmlDestinationSettings>))]
public sealed class StylePassthroughTtmlDestinationSettings : OpenStringEnum<StylePassthroughTtmlDestinationSettings>
{
    private StylePassthroughTtmlDestinationSettings(string value) : base(value)
    {
    }

    public static readonly StylePassthroughTtmlDestinationSettings Enabled = new("ENABLED");

    public static readonly StylePassthroughTtmlDestinationSettings Disabled = new("DISABLED");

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
