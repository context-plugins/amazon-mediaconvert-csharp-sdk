using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether the Text spacing in your captions is set by the captions grid, or varies depending on letter width. Choose fixed grid to conform to the spacing specified in the captions file more accurately. Choose proportional to make the text easier to read for closed captions. Within your job settings, all of your DVB-Sub settings must be identical.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TeletextSpacingDvbSubDestinationSettings>))]
public sealed class TeletextSpacingDvbSubDestinationSettings : OpenStringEnum<TeletextSpacingDvbSubDestinationSettings>
{
    private TeletextSpacingDvbSubDestinationSettings(string value) : base(value)
    {
    }

    public static readonly TeletextSpacingDvbSubDestinationSettings FixedGrid = new("FIXED_GRID");

    public static readonly TeletextSpacingDvbSubDestinationSettings Proportional = new("PROPORTIONAL");

    public static readonly TeletextSpacingDvbSubDestinationSettings Auto = new("AUTO");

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
