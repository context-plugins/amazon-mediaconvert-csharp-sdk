using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the font weight of the caption text. If Style passthrough is set to enabled, leave blank to pass through the font weight from your input captions. If Style passthrough is set to disabled, leave blank to use the default normal weight.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FontWeight>))]
public sealed class FontWeight : OpenStringEnum<FontWeight>
{
    private FontWeight(string value) : base(value)
    {
    }

    public static readonly FontWeight Normal = new("NORMAL");

    public static readonly FontWeight Bold = new("BOLD");

    public TResult Match<TResult>(Func<TResult> onNormal, Func<TResult> onBold, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Normal => onNormal(),
            _ when this == Bold => onBold(),
            _ => otherwise(Value)
        };

    public void Match(Action onNormal, Action onBold, Action<string> otherwise)
    {
        if (this == Normal) onNormal();
        else if (this == Bold) onBold();
        else otherwise(Value);
    }
}
