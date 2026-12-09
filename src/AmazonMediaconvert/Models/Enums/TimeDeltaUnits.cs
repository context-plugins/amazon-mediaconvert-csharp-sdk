using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you use the setting Time delta to adjust the sync between your sidecar captions and your video, use this setting to specify the units for the delta that you specify. When you don't specify a value for Time delta units, MediaConvert uses seconds by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimeDeltaUnits>))]
public sealed class TimeDeltaUnits : OpenStringEnum<TimeDeltaUnits>
{
    private TimeDeltaUnits(string value) : base(value)
    {
    }

    public static readonly TimeDeltaUnits Seconds = new("SECONDS");

    public static readonly TimeDeltaUnits Milliseconds = new("MILLISECONDS");

    public TResult Match<TResult>(Func<TResult> onSeconds,
        Func<TResult> onMilliseconds,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Seconds => onSeconds(),
            _ when this == Milliseconds => onMilliseconds(),
            _ => otherwise(Value)
        };

    public void Match(Action onSeconds, Action onMilliseconds, Action<string> otherwise)
    {
        if (this == Seconds) onSeconds();
        else if (this == Milliseconds) onMilliseconds();
        else otherwise(Value);
    }
}
