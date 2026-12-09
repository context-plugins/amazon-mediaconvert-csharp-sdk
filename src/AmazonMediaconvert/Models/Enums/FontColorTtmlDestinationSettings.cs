using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the color of the captions text. If Style passthrough is set to enabled, leave blank or set to Auto to pass through the font color from your input captions. If Style passthrough is set to disabled, leave blank or set to Auto to use the default white.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FontColorTtmlDestinationSettings>))]
public sealed class FontColorTtmlDestinationSettings : OpenStringEnum<FontColorTtmlDestinationSettings>
{
    private FontColorTtmlDestinationSettings(string value) : base(value)
    {
    }

    public static readonly FontColorTtmlDestinationSettings White = new("WHITE");

    public static readonly FontColorTtmlDestinationSettings Black = new("BLACK");

    public static readonly FontColorTtmlDestinationSettings Yellow = new("YELLOW");

    public static readonly FontColorTtmlDestinationSettings Red = new("RED");

    public static readonly FontColorTtmlDestinationSettings Green = new("GREEN");

    public static readonly FontColorTtmlDestinationSettings Blue = new("BLUE");

    public static readonly FontColorTtmlDestinationSettings Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onWhite,
        Func<TResult> onBlack,
        Func<TResult> onYellow,
        Func<TResult> onRed,
        Func<TResult> onGreen,
        Func<TResult> onBlue,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == White => onWhite(),
            _ when this == Black => onBlack(),
            _ when this == Yellow => onYellow(),
            _ when this == Red => onRed(),
            _ when this == Green => onGreen(),
            _ when this == Blue => onBlue(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onWhite,
        Action onBlack,
        Action onYellow,
        Action onRed,
        Action onGreen,
        Action onBlue,
        Action onAuto,
        Action<string> otherwise)
    {
        if (this == White) onWhite();
        else if (this == Black) onBlack();
        else if (this == Yellow) onYellow();
        else if (this == Red) onRed();
        else if (this == Green) onGreen();
        else if (this == Blue) onBlue();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
