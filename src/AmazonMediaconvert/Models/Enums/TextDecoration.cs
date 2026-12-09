using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the text decoration of the caption text. If Style passthrough is set to enabled, leave blank to pass through the text decoration from your input captions. If Style passthrough is set to disabled, leave blank to use the default of none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TextDecoration>))]
public sealed class TextDecoration : OpenStringEnum<TextDecoration>
{
    private TextDecoration(string value) : base(value)
    {
    }

    public static readonly TextDecoration None = new("NONE");

    public static readonly TextDecoration Underline = new("UNDERLINE");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onUnderline, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Underline => onUnderline(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onUnderline, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Underline) onUnderline();
        else otherwise(Value);
    }
}
