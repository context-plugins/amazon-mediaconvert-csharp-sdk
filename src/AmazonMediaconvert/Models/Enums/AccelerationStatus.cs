using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Describes whether the current job is running with accelerated transcoding. For jobs that have Acceleration (AccelerationMode) set to DISABLED, AccelerationStatus is always NOT_APPLICABLE. For jobs that have Acceleration (AccelerationMode) set to ENABLED or PREFERRED, AccelerationStatus is one of the other states. AccelerationStatus is IN_PROGRESS initially, while the service determines whether the input files and job settings are compatible with accelerated transcoding. If they are, AcclerationStatus is ACCELERATED. If your input files and job settings aren't compatible with accelerated transc
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccelerationStatus>))]
public sealed class AccelerationStatus : OpenStringEnum<AccelerationStatus>
{
    private AccelerationStatus(string value) : base(value)
    {
    }

    public static readonly AccelerationStatus NotApplicable = new("NOT_APPLICABLE");

    public static readonly AccelerationStatus InProgress = new("IN_PROGRESS");

    public static readonly AccelerationStatus Accelerated = new("ACCELERATED");

    public static readonly AccelerationStatus NotAccelerated = new("NOT_ACCELERATED");

    public TResult Match<TResult>(Func<TResult> onNotApplicable,
        Func<TResult> onInProgress,
        Func<TResult> onAccelerated,
        Func<TResult> onNotAccelerated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotApplicable => onNotApplicable(),
            _ when this == InProgress => onInProgress(),
            _ when this == Accelerated => onAccelerated(),
            _ when this == NotAccelerated => onNotAccelerated(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotApplicable,
        Action onInProgress,
        Action onAccelerated,
        Action onNotAccelerated,
        Action<string> otherwise)
    {
        if (this == NotApplicable) onNotApplicable();
        else if (this == InProgress) onInProgress();
        else if (this == Accelerated) onAccelerated();
        else if (this == NotAccelerated) onNotAccelerated();
        else otherwise(Value);
    }
}
