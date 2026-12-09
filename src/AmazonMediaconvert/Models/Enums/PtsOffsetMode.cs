using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the initial presentation timestamp (PTS) offset for your transport stream output. To let MediaConvert automatically determine the initial PTS offset: Keep the default value, Auto. We recommend that you choose Auto for the widest player compatibility. The initial PTS will be at least two seconds and vary depending on your output's bitrate, HRD buffer size and HRD buffer initial fill percentage. To manually specify an initial PTS offset: Choose Seconds or Milliseconds. Then specify the number of seconds or milliseconds with PTS offset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PtsOffsetMode>))]
public sealed class PtsOffsetMode : OpenStringEnum<PtsOffsetMode>
{
    private PtsOffsetMode(string value) : base(value)
    {
    }

    public static readonly PtsOffsetMode Auto = new("AUTO");

    public static readonly PtsOffsetMode Seconds = new("SECONDS");

    public static readonly PtsOffsetMode Milliseconds = new("MILLISECONDS");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onSeconds,
        Func<TResult> onMilliseconds,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Seconds => onSeconds(),
            _ when this == Milliseconds => onMilliseconds(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onSeconds, Action onMilliseconds, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Seconds) onSeconds();
        else if (this == Milliseconds) onMilliseconds();
        else otherwise(Value);
    }
}
