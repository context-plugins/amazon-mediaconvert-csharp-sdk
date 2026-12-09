using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Use Quality tuning level to choose how many transcoding passes MediaConvert does with your video. When you choose Multi-pass, your video quality is better and your output bitrate is more accurate. That is, the actual bitrate of your output is closer to the target bitrate defined in the specification. When you choose Single-pass, your encoding time is faster. The default behavior is Single-pass.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QualityTuningLevel>))]
public sealed class QualityTuningLevel : OpenStringEnum<QualityTuningLevel>
{
    private QualityTuningLevel(string value) : base(value)
    {
    }

    public static readonly QualityTuningLevel SinglePass = new("SINGLE_PASS");

    public static readonly QualityTuningLevel MultiPass = new("MULTI_PASS");

    public TResult Match<TResult>(Func<TResult> onSinglePass,
        Func<TResult> onMultiPass,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SinglePass => onSinglePass(),
            _ when this == MultiPass => onMultiPass(),
            _ => otherwise(Value)
        };

    public void Match(Action onSinglePass, Action onMultiPass, Action<string> otherwise)
    {
        if (this == SinglePass) onSinglePass();
        else if (this == MultiPass) onMultiPass();
        else otherwise(Value);
    }
}
