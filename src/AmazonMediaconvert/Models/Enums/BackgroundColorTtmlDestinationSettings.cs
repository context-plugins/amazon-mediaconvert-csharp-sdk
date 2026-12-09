using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the color of the rectangle behind the captions. If Style passthrough is set to enabled, leave blank or set to Auto to pass through the background color from your input captions. If Style passthrough is set to disabled, leave blank or set to Auto to use the default black.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BackgroundColorTtmlDestinationSettings>))]
public sealed class BackgroundColorTtmlDestinationSettings : OpenStringEnum<BackgroundColorTtmlDestinationSettings>
{
    private BackgroundColorTtmlDestinationSettings(string value) : base(value)
    {
    }

    public static readonly BackgroundColorTtmlDestinationSettings None = new("NONE");

    public static readonly BackgroundColorTtmlDestinationSettings Black = new("BLACK");

    public static readonly BackgroundColorTtmlDestinationSettings White = new("WHITE");

    public static readonly BackgroundColorTtmlDestinationSettings Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onBlack,
        Func<TResult> onWhite,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Black => onBlack(),
            _ when this == White => onWhite(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onBlack, Action onWhite, Action onAuto, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Black) onBlack();
        else if (this == White) onWhite();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
