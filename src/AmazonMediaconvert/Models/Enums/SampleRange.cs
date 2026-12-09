using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If the sample range metadata in your input video is accurate, or if you don't know about sample range, keep the default value, Follow, for this setting. When you do, the service automatically detects your input sample range. If your input video has metadata indicating the wrong sample range, specify the accurate sample range here. When you do, MediaConvert ignores any sample range information in the input metadata. Regardless of whether MediaConvert uses the input sample range or the sample range that you specify, MediaConvert uses the sample range for transcoding and also writes it to the out
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SampleRange>))]
public sealed class SampleRange : OpenStringEnum<SampleRange>
{
    private SampleRange(string value) : base(value)
    {
    }

    public static readonly SampleRange Follow = new("FOLLOW");

    public static readonly SampleRange FullRange = new("FULL_RANGE");

    public static readonly SampleRange LimitedRange = new("LIMITED_RANGE");

    public TResult Match<TResult>(Func<TResult> onFollow,
        Func<TResult> onFullRange,
        Func<TResult> onLimitedRange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Follow => onFollow(),
            _ when this == FullRange => onFullRange(),
            _ when this == LimitedRange => onLimitedRange(),
            _ => otherwise(Value)
        };

    public void Match(Action onFollow, Action onFullRange, Action onLimitedRange, Action<string> otherwise)
    {
        if (this == Follow) onFollow();
        else if (this == FullRange) onFullRange();
        else if (this == LimitedRange) onLimitedRange();
        else otherwise(Value);
    }
}
