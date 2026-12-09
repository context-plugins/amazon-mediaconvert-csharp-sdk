using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When enabled the output audio is corrected using the chosen algorithm. If disabled, the audio will be measured but not adjusted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AlgorithmControl>))]
public sealed class AlgorithmControl : OpenStringEnum<AlgorithmControl>
{
    private AlgorithmControl(string value) : base(value)
    {
    }

    public static readonly AlgorithmControl CorrectAudio = new("CORRECT_AUDIO");

    public static readonly AlgorithmControl MeasureOnly = new("MEASURE_ONLY");

    public TResult Match<TResult>(Func<TResult> onCorrectAudio,
        Func<TResult> onMeasureOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CorrectAudio => onCorrectAudio(),
            _ when this == MeasureOnly => onMeasureOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onCorrectAudio, Action onMeasureOnly, Action<string> otherwise)
    {
        if (this == CorrectAudio) onCorrectAudio();
        else if (this == MeasureOnly) onMeasureOnly();
        else otherwise(Value);
    }
}
