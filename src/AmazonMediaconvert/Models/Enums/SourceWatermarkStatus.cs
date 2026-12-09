using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Required. Specify whether your source content already contains Nielsen non-linear watermarks. When you set this value to Watermarked, the service fails the job. Nielsen requires that you add non-linear watermarking to only clean content that doesn't already have non-linear Nielsen watermarks.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceWatermarkStatus>))]
public sealed class SourceWatermarkStatus : OpenStringEnum<SourceWatermarkStatus>
{
    private SourceWatermarkStatus(string value) : base(value)
    {
    }

    public static readonly SourceWatermarkStatus Clean = new("CLEAN");

    public static readonly SourceWatermarkStatus Watermarked = new("WATERMARKED");

    public TResult Match<TResult>(Func<TResult> onClean,
        Func<TResult> onWatermarked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Clean => onClean(),
            _ when this == Watermarked => onWatermarked(),
            _ => otherwise(Value)
        };

    public void Match(Action onClean, Action onWatermarked, Action<string> otherwise)
    {
        if (this == Clean) onClean();
        else if (this == Watermarked) onWatermarked();
        else otherwise(Value);
    }
}
