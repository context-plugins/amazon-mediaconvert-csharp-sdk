using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Use Quality tuning level to choose how you want to trade off encoding speed for output video quality. The default behavior is faster, lower quality, single-pass encoding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QualityTuningLevelMpeg2Settings>))]
public sealed class QualityTuningLevelMpeg2Settings : OpenStringEnum<QualityTuningLevelMpeg2Settings>
{
    private QualityTuningLevelMpeg2Settings(string value) : base(value)
    {
    }

    public static readonly QualityTuningLevelMpeg2Settings SinglePass = new("SINGLE_PASS");

    public static readonly QualityTuningLevelMpeg2Settings MultiPass = new("MULTI_PASS");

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
