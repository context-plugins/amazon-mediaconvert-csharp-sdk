using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how MediaConvert limits the color sample range for this output. To create a limited range output from a full range input: Choose Limited range squeeze. For full range inputs, MediaConvert performs a linear offset to color samples equally across all pixels and frames. Color samples in 10-bit outputs are limited to 64 through 940, and 8-bit outputs are limited to 16 through 235. Note: For limited range inputs, values for color samples are passed through to your output unchanged. MediaConvert does not limit the sample range. To correct pixels in your input that are out of range or out of
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SampleRangeConversion>))]
public sealed class SampleRangeConversion : OpenStringEnum<SampleRangeConversion>
{
    private SampleRangeConversion(string value) : base(value)
    {
    }

    public static readonly SampleRangeConversion LimitedRangeSqueeze = new("LIMITED_RANGE_SQUEEZE");

    public static readonly SampleRangeConversion None = new("NONE");

    public static readonly SampleRangeConversion LimitedRangeClip = new("LIMITED_RANGE_CLIP");

    public TResult Match<TResult>(Func<TResult> onLimitedRangeSqueeze,
        Func<TResult> onNone,
        Func<TResult> onLimitedRangeClip,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LimitedRangeSqueeze => onLimitedRangeSqueeze(),
            _ when this == None => onNone(),
            _ when this == LimitedRangeClip => onLimitedRangeClip(),
            _ => otherwise(Value)
        };

    public void Match(Action onLimitedRangeSqueeze, Action onNone, Action onLimitedRangeClip, Action<string> otherwise)
    {
        if (this == LimitedRangeSqueeze) onLimitedRangeSqueeze();
        else if (this == None) onNone();
        else if (this == LimitedRangeClip) onLimitedRangeClip();
        else otherwise(Value);
    }
}
