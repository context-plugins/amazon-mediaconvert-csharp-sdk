using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to LEGACY, the segment target duration is always rounded up to the nearest integer value above its current value in seconds. When set to SPEC\\_COMPLIANT, the segment target duration is rounded up to the nearest integer value if fraction seconds are greater than or equal to 0.5 (&gt;= 0.5) and rounded down if less than 0.5 (&lt; 0.5). You may need to use LEGACY if your client needs to ensure that the target duration is always longer than the actual duration of the segment. Some older players may experience interrupted playback when the actual duration of a track in a segment is longer than
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetDurationCompatibilityMode>))]
public sealed class TargetDurationCompatibilityMode : OpenStringEnum<TargetDurationCompatibilityMode>
{
    private TargetDurationCompatibilityMode(string value) : base(value)
    {
    }

    public static readonly TargetDurationCompatibilityMode Legacy = new("LEGACY");

    public static readonly TargetDurationCompatibilityMode SpecCompliant = new("SPEC_COMPLIANT");

    public TResult Match<TResult>(Func<TResult> onLegacy,
        Func<TResult> onSpecCompliant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Legacy => onLegacy(),
            _ when this == SpecCompliant => onSpecCompliant(),
            _ => otherwise(Value)
        };

    public void Match(Action onLegacy, Action onSpecCompliant, Action<string> otherwise)
    {
        if (this == Legacy) onLegacy();
        else if (this == SpecCompliant) onSpecCompliant();
        else otherwise(Value);
    }
}
