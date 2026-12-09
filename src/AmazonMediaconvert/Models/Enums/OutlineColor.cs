using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify font outline color. Leave Outline color blank and set Style passthrough to enabled to use the font outline color data from your input captions, if present.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutlineColor>))]
public sealed class OutlineColor : OpenStringEnum<OutlineColor>
{
    private OutlineColor(string value) : base(value)
    {
    }

    public static readonly OutlineColor Black = new("BLACK");

    public static readonly OutlineColor White = new("WHITE");

    public static readonly OutlineColor Yellow = new("YELLOW");

    public static readonly OutlineColor Red = new("RED");

    public static readonly OutlineColor Green = new("GREEN");

    public static readonly OutlineColor Blue = new("BLUE");

    public static readonly OutlineColor Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onBlack,
        Func<TResult> onWhite,
        Func<TResult> onYellow,
        Func<TResult> onRed,
        Func<TResult> onGreen,
        Func<TResult> onBlue,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Black => onBlack(),
            _ when this == White => onWhite(),
            _ when this == Yellow => onYellow(),
            _ when this == Red => onRed(),
            _ when this == Green => onGreen(),
            _ when this == Blue => onBlue(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlack,
        Action onWhite,
        Action onYellow,
        Action onRed,
        Action onGreen,
        Action onBlue,
        Action onAuto,
        Action<string> otherwise)
    {
        if (this == Black) onBlack();
        else if (this == White) onWhite();
        else if (this == Yellow) onYellow();
        else if (this == Red) onRed();
        else if (this == Green) onGreen();
        else if (this == Blue) onBlue();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
