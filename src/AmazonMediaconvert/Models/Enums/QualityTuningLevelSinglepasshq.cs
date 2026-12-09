using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Use Quality tuning level to choose how you want to trade off encoding speed for output video quality. The default behavior is faster, lower quality, single-pass encoding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QualityTuningLevelSinglepasshq>))]
public sealed class QualityTuningLevelSinglepasshq : OpenStringEnum<QualityTuningLevelSinglepasshq>
{
    private QualityTuningLevelSinglepasshq(string value) : base(value)
    {
    }

    public static readonly QualityTuningLevelSinglepasshq SinglePass = new("SINGLE_PASS");

    public static readonly QualityTuningLevelSinglepasshq SinglePassHq = new("SINGLE_PASS_HQ");

    public static readonly QualityTuningLevelSinglepasshq MultiPassHq = new("MULTI_PASS_HQ");

    public TResult Match<TResult>(Func<TResult> onSinglePass,
        Func<TResult> onSinglePassHq,
        Func<TResult> onMultiPassHq,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SinglePass => onSinglePass(),
            _ when this == SinglePassHq => onSinglePassHq(),
            _ when this == MultiPassHq => onMultiPassHq(),
            _ => otherwise(Value)
        };

    public void Match(Action onSinglePass, Action onSinglePassHq, Action onMultiPassHq, Action<string> otherwise)
    {
        if (this == SinglePass) onSinglePass();
        else if (this == SinglePassHq) onSinglePassHq();
        else if (this == MultiPassHq) onMultiPassHq();
        else otherwise(Value);
    }
}
