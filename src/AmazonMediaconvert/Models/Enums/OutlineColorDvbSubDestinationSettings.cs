using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify font outline color. Leave Outline color blank and set Style passthrough to enabled to use the font outline color data from your input captions, if present. Within your job settings, all of your DVB-Sub settings must be identical.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutlineColorDvbSubDestinationSettings>))]
public sealed class OutlineColorDvbSubDestinationSettings : OpenStringEnum<OutlineColorDvbSubDestinationSettings>
{
    private OutlineColorDvbSubDestinationSettings(string value) : base(value)
    {
    }

    public static readonly OutlineColorDvbSubDestinationSettings Black = new("BLACK");

    public static readonly OutlineColorDvbSubDestinationSettings White = new("WHITE");

    public static readonly OutlineColorDvbSubDestinationSettings Yellow = new("YELLOW");

    public static readonly OutlineColorDvbSubDestinationSettings Red = new("RED");

    public static readonly OutlineColorDvbSubDestinationSettings Green = new("GREEN");

    public static readonly OutlineColorDvbSubDestinationSettings Blue = new("BLUE");

    public static readonly OutlineColorDvbSubDestinationSettings Auto = new("AUTO");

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
