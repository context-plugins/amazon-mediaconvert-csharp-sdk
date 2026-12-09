using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// To create an output that complies with the XAVC file format guidelines for interoperability, keep the default value, Drop frames for compliance. To include all frames from your input in this output, keep the default setting, Allow any duration. The number of frames that MediaConvert excludes when you set this to Drop frames for compliance depends on the output frame rate and duration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DurationMode>))]
public sealed class DurationMode : OpenStringEnum<DurationMode>
{
    private DurationMode(string value) : base(value)
    {
    }

    public static readonly DurationMode AllowAnyDuration = new("ALLOW_ANY_DURATION");

    public static readonly DurationMode DropFramesForCompliance = new("DROP_FRAMES_FOR_COMPLIANCE");

    public TResult Match<TResult>(Func<TResult> onAllowAnyDuration,
        Func<TResult> onDropFramesForCompliance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllowAnyDuration => onAllowAnyDuration(),
            _ when this == DropFramesForCompliance => onDropFramesForCompliance(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllowAnyDuration, Action onDropFramesForCompliance, Action<string> otherwise)
    {
        if (this == AllowAnyDuration) onAllowAnyDuration();
        else if (this == DropFramesForCompliance) onDropFramesForCompliance();
        else otherwise(Value);
    }
}
