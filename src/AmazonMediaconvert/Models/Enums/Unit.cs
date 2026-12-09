using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the Unit type to use when you enter a value for X position, Y position, Width, or Height. You can choose Pixels or Percentage. Leave blank to use the default value, Pixels.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit Pixels = new("PIXELS");

    public static readonly Unit Percentage = new("PERCENTAGE");

    public TResult Match<TResult>(Func<TResult> onPixels,
        Func<TResult> onPercentage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pixels => onPixels(),
            _ when this == Percentage => onPercentage(),
            _ => otherwise(Value)
        };

    public void Match(Action onPixels, Action onPercentage, Action<string> otherwise)
    {
        if (this == Pixels) onPixels();
        else if (this == Percentage) onPercentage();
        else otherwise(Value);
    }
}
