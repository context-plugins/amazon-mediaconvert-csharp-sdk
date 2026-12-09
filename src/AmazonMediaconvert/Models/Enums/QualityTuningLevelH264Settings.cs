using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The Quality tuning level you choose represents a trade-off between the encoding speed of your job and the output video quality. For the fastest encoding speed at the cost of video quality: Choose Single pass. For a good balance between encoding speed and video quality: Leave blank or keep the default value Single pass HQ. For the best video quality, at the cost of encoding speed: Choose Multi pass HQ. MediaConvert performs an analysis pass on your input followed by an encoding pass. Outputs that use this feature incur pro-tier pricing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QualityTuningLevelH264Settings>))]
public sealed class QualityTuningLevelH264Settings : OpenStringEnum<QualityTuningLevelH264Settings>
{
    private QualityTuningLevelH264Settings(string value) : base(value)
    {
    }

    public static readonly QualityTuningLevelH264Settings SinglePass = new("SINGLE_PASS");

    public static readonly QualityTuningLevelH264Settings SinglePassHq = new("SINGLE_PASS_HQ");

    public static readonly QualityTuningLevelH264Settings MultiPassHq = new("MULTI_PASS_HQ");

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
