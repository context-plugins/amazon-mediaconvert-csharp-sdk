using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the color of the burned-in captions text. Leave Font color blank and set Style passthrough to enabled to use the font color data from your input captions, if present.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FontColor>))]
public sealed class FontColor : OpenStringEnum<FontColor>
{
    private FontColor(string value) : base(value)
    {
    }

    public static readonly FontColor White = new("WHITE");

    public static readonly FontColor Black = new("BLACK");

    public static readonly FontColor Yellow = new("YELLOW");

    public static readonly FontColor Red = new("RED");

    public static readonly FontColor Green = new("GREEN");

    public static readonly FontColor Blue = new("BLUE");

    public static readonly FontColor Hex = new("HEX");

    public static readonly FontColor Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onWhite,
        Func<TResult> onBlack,
        Func<TResult> onYellow,
        Func<TResult> onRed,
        Func<TResult> onGreen,
        Func<TResult> onBlue,
        Func<TResult> onHex,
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
            _ when this == Hex => onHex(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onWhite,
        Action onBlack,
        Action onYellow,
        Action onRed,
        Action onGreen,
        Action onBlue,
        Action onHex,
        Action onAuto,
        Action<string> otherwise)
    {
        if (this == White) onWhite();
        else if (this == Black) onBlack();
        else if (this == Yellow) onYellow();
        else if (this == Red) onRed();
        else if (this == Green) onGreen();
        else if (this == Blue) onBlue();
        else if (this == Hex) onHex();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
