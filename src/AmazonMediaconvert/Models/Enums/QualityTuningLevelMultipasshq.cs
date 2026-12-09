using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Use Quality tuning level to choose how you want to trade off encoding speed for output video quality. The default behavior is faster, lower quality, multi-pass encoding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QualityTuningLevelMultipasshq>))]
public sealed class QualityTuningLevelMultipasshq : OpenStringEnum<QualityTuningLevelMultipasshq>
{
    private QualityTuningLevelMultipasshq(string value) : base(value)
    {
    }

    public static readonly QualityTuningLevelMultipasshq MultiPass = new("MULTI_PASS");

    public static readonly QualityTuningLevelMultipasshq MultiPassHq = new("MULTI_PASS_HQ");

    public TResult Match<TResult>(Func<TResult> onMultiPass,
        Func<TResult> onMultiPassHq,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MultiPass => onMultiPass(),
            _ when this == MultiPassHq => onMultiPassHq(),
            _ => otherwise(Value)
        };

    public void Match(Action onMultiPass, Action onMultiPassHq, Action<string> otherwise)
    {
        if (this == MultiPass) onMultiPass();
        else if (this == MultiPassHq) onMultiPassHq();
        else otherwise(Value);
    }
}
