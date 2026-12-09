using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether the text spacing in your captions is set by the captions grid, or varies depending on letter width. Choose fixed grid to conform to the spacing specified in the captions file more accurately. Choose proportional to make the text easier to read for closed captions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TeletextSpacing>))]
public sealed class TeletextSpacing : OpenStringEnum<TeletextSpacing>
{
    private TeletextSpacing(string value) : base(value)
    {
    }

    public static readonly TeletextSpacing FixedGrid = new("FIXED_GRID");

    public static readonly TeletextSpacing Proportional = new("PROPORTIONAL");

    public static readonly TeletextSpacing Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onFixedGrid,
        Func<TResult> onProportional,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FixedGrid => onFixedGrid(),
            _ when this == Proportional => onProportional(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onFixedGrid, Action onProportional, Action onAuto, Action<string> otherwise)
    {
        if (this == FixedGrid) onFixedGrid();
        else if (this == Proportional) onProportional();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
