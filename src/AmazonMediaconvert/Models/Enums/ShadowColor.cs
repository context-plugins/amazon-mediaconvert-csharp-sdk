using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the color of the shadow cast by the captions. Leave Shadow color blank and set Style passthrough to enabled to use the shadow color data from your input captions, if present.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShadowColor>))]
public sealed class ShadowColor : OpenStringEnum<ShadowColor>
{
    private ShadowColor(string value) : base(value)
    {
    }

    public static readonly ShadowColor None = new("NONE");

    public static readonly ShadowColor Black = new("BLACK");

    public static readonly ShadowColor White = new("WHITE");

    public static readonly ShadowColor Auto = new("AUTO");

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
