using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Controls the amount of phase-shift applied to the surround channels. Only used for 3/2 coding mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PhaseControl>))]
public sealed class PhaseControl : OpenStringEnum<PhaseControl>
{
    private PhaseControl(string value) : base(value)
    {
    }

    public static readonly PhaseControl Shift90Degrees = new("SHIFT_90_DEGREES");

    public static readonly PhaseControl NoShift = new("NO_SHIFT");

    public TResult Match<TResult>(Func<TResult> onShift90Degrees,
        Func<TResult> onNoShift,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Shift90Degrees => onShift90Degrees(),
            _ when this == NoShift => onNoShift(),
            _ => otherwise(Value)
        };

    public void Match(Action onShift90Degrees, Action onNoShift, Action<string> otherwise)
    {
        if (this == Shift90Degrees) onShift90Degrees();
        else if (this == NoShift) onNoShift();
        else otherwise(Value);
    }
}
