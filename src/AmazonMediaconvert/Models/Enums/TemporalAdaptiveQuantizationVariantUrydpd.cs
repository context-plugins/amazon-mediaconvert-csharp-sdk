using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Keep the default value, Enabled, to adjust quantization within each frame based on temporal variation of content complexity. When you enable this feature, the encoder uses fewer bits on areas of the frame that aren't moving and uses more bits on complex objects with sharp edges that move a lot. For example, this feature improves the readability of text tickers on newscasts and scoreboards on sports matches. Enabling this feature will almost always improve your video quality. Note, though, that this feature doesn't take into account where the viewer's attention is likely to be. If viewers are l
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemporalAdaptiveQuantizationVariantUrydpd>))]
public sealed class TemporalAdaptiveQuantizationVariantUrydpd : OpenStringEnum<TemporalAdaptiveQuantizationVariantUrydpd>
{
    private TemporalAdaptiveQuantizationVariantUrydpd(string value) : base(value)
    {
    }

    public static readonly TemporalAdaptiveQuantizationVariantUrydpd Disabled = new("DISABLED");

    public static readonly TemporalAdaptiveQuantizationVariantUrydpd Enabled = new("ENABLED");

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
