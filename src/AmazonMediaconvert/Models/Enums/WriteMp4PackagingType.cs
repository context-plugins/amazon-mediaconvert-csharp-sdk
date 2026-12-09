using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how SPS and PPS NAL units are written in your output MP4 container, according to ISO/IEC 14496-15. If the location of these parameters doesn't matter in your workflow: Keep the default value, AVC1. MediaConvert writes SPS and PPS NAL units in the sample description ('stsd') box (but not into samples directly). To write SPS and PPS NAL units directly into samples (but not in the 'stsd' box): Choose AVC3. When you do, note that your output might not play properly with some downstream systems or players.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriteMp4PackagingType>))]
public sealed class WriteMp4PackagingType : OpenStringEnum<WriteMp4PackagingType>
{
    private WriteMp4PackagingType(string value) : base(value)
    {
    }

    public static readonly WriteMp4PackagingType Avc1 = new("AVC1");

    public static readonly WriteMp4PackagingType Avc3 = new("AVC3");

    public TResult Match<TResult>(Func<TResult> onAvc1, Func<TResult> onAvc3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Avc1 => onAvc1(),
            _ when this == Avc3 => onAvc3(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvc1, Action onAvc3, Action<string> otherwise)
    {
        if (this == Avc1) onAvc1();
        else if (this == Avc3) onAvc3();
        else otherwise(Value);
    }
}
