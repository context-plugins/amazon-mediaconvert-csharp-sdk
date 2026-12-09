using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Ignore this setting unless Style Passthrough is set to Enabled and Font color set to Black, Yellow, Red, Green, Blue, or Hex. Use Apply font color for additional font color controls. When you choose White text only, or leave blank, your font color setting only applies to white text in your input captions. For example, if your font color setting is Yellow, and your input captions have red and white text, your output captions will have red and yellow text. When you choose ALL_TEXT, your font color setting applies to all of your output captions text.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplyFontColorDvbSubDestinationSettings>))]
public sealed class ApplyFontColorDvbSubDestinationSettings : OpenStringEnum<ApplyFontColorDvbSubDestinationSettings>
{
    private ApplyFontColorDvbSubDestinationSettings(string value) : base(value)
    {
    }

    public static readonly ApplyFontColorDvbSubDestinationSettings WhiteTextOnly = new("WHITE_TEXT_ONLY");

    public static readonly ApplyFontColorDvbSubDestinationSettings AllText = new("ALL_TEXT");

    public TResult Match<TResult>(Func<TResult> onWhiteTextOnly,
        Func<TResult> onAllText,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WhiteTextOnly => onWhiteTextOnly(),
            _ when this == AllText => onAllText(),
            _ => otherwise(Value)
        };

    public void Match(Action onWhiteTextOnly, Action onAllText, Action<string> otherwise)
    {
        if (this == WhiteTextOnly) onWhiteTextOnly();
        else if (this == AllText) onAllText();
        else otherwise(Value);
    }
}
