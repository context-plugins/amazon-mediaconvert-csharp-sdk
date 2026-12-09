using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the font style of the caption text. If Style passthrough is set to enabled, leave blank to pass through the font style from your input captions. If Style passthrough is set to disabled, leave blank to use the default normal style.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FontStyle>))]
public sealed class FontStyle : OpenStringEnum<FontStyle>
{
    private FontStyle(string value) : base(value)
    {
    }

    public static readonly FontStyle Normal = new("NORMAL");

    public static readonly FontStyle Italic = new("ITALIC");

    public TResult Match<TResult>(Func<TResult> onNormal, Func<TResult> onItalic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Normal => onNormal(),
            _ when this == Italic => onItalic(),
            _ => otherwise(Value)
        };

    public void Match(Action onNormal, Action onItalic, Action<string> otherwise)
    {
        if (this == Normal) onNormal();
        else if (this == Italic) onItalic();
        else otherwise(Value);
    }
}
