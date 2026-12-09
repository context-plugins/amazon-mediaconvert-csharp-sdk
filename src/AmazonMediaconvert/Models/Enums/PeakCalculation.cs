using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If set to TRUE_PEAK, calculate and log the TruePeak for each output's audio track loudness.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PeakCalculation>))]
public sealed class PeakCalculation : OpenStringEnum<PeakCalculation>
{
    private PeakCalculation(string value) : base(value)
    {
    }

    public static readonly PeakCalculation TruePeak = new("TRUE_PEAK");

    public static readonly PeakCalculation None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onTruePeak, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TruePeak => onTruePeak(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onTruePeak, Action onNone, Action<string> otherwise)
    {
        if (this == TruePeak) onTruePeak();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
