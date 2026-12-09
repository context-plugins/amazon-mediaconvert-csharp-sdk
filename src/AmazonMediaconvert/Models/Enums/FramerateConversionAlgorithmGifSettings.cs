using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Specify how the transcoder performs framerate conversion. The default behavior is to use Drop duplicate (DUPLICATE_DROP) conversion. When you choose Interpolate (INTERPOLATE) instead, the conversion produces smoother motion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FramerateConversionAlgorithmGifSettings>))]
public sealed class FramerateConversionAlgorithmGifSettings : OpenStringEnum<FramerateConversionAlgorithmGifSettings>
{
    private FramerateConversionAlgorithmGifSettings(string value) : base(value)
    {
    }

    public static readonly FramerateConversionAlgorithmGifSettings DuplicateDrop = new("DUPLICATE_DROP");

    public static readonly FramerateConversionAlgorithmGifSettings Interpolate = new("INTERPOLATE");

    public TResult Match<TResult>(Func<TResult> onDuplicateDrop,
        Func<TResult> onInterpolate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DuplicateDrop => onDuplicateDrop(),
            _ when this == Interpolate => onInterpolate(),
            _ => otherwise(Value)
        };

    public void Match(Action onDuplicateDrop, Action onInterpolate, Action<string> otherwise)
    {
        if (this == DuplicateDrop) onDuplicateDrop();
        else if (this == Interpolate) onInterpolate();
        else otherwise(Value);
    }
}
