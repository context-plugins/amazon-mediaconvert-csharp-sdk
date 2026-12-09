using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the video sample composition time offset mode in the output fMP4 TRUN box. For wider player compatibility, set Video composition offsets to Unsigned or leave blank. The earliest presentation time may be greater than zero, and sample composition time offsets will increment using unsigned integers. For strict fMP4 video and audio timing, set Video composition offsets to Signed. The earliest presentation time will be equal to zero, and sample composition time offsets will increment using signed integers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VideoCompositionOffsets>))]
public sealed class VideoCompositionOffsets : OpenStringEnum<VideoCompositionOffsets>
{
    private VideoCompositionOffsets(string value) : base(value)
    {
    }

    public static readonly VideoCompositionOffsets Signed = new("SIGNED");

    public static readonly VideoCompositionOffsets Unsigned = new("UNSIGNED");

    public TResult Match<TResult>(Func<TResult> onSigned, Func<TResult> onUnsigned, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Signed => onSigned(),
            _ when this == Unsigned => onUnsigned(),
            _ => otherwise(Value)
        };

    public void Match(Action onSigned, Action onUnsigned, Action<string> otherwise)
    {
        if (this == Signed) onSigned();
        else if (this == Unsigned) onUnsigned();
        else otherwise(Value);
    }
}
