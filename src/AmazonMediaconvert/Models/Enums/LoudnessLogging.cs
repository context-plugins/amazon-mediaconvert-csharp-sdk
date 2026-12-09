using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If set to LOG, log each output's audio track loudness to a CSV file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LoudnessLogging>))]
public sealed class LoudnessLogging : OpenStringEnum<LoudnessLogging>
{
    private LoudnessLogging(string value) : base(value)
    {
    }

    public static readonly LoudnessLogging Log = new("LOG");

    public static readonly LoudnessLogging DontLog = new("DONT_LOG");

    public TResult Match<TResult>(Func<TResult> onLog, Func<TResult> onDontLog, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Log => onLog(),
            _ when this == DontLog => onDontLog(),
            _ => otherwise(Value)
        };

    public void Match(Action onLog, Action onDontLog, Action<string> otherwise)
    {
        if (this == Log) onLog();
        else if (this == DontLog) onDontLog();
        else otherwise(Value);
    }
}
