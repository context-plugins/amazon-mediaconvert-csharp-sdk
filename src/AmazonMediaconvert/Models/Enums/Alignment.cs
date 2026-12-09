using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the alignment of your captions. If no explicit x_position is provided, setting alignment to centered will placethe captions at the bottom center of the output. Similarly, setting a left alignment willalign captions to the bottom left of the output. If x and y positions are given in conjunction with the alignment parameter, the font will be justified (either left or centered) relative to those coordinates.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Alignment>))]
public sealed class Alignment : OpenStringEnum<Alignment>
{
    private Alignment(string value) : base(value)
    {
    }

    public static readonly Alignment Centered = new("CENTERED");

    public static readonly Alignment Left = new("LEFT");

    public static readonly Alignment Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onCentered,
        Func<TResult> onLeft,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Centered => onCentered(),
            _ when this == Left => onLeft(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onCentered, Action onLeft, Action onAuto, Action<string> otherwise)
    {
        if (this == Centered) onCentered();
        else if (this == Left) onLeft();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
