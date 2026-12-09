using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If the location of parameter set NAL units doesn't matter in your workflow, ignore this setting. Use this setting only with CMAF or DASH outputs, or with standalone file outputs in an MPEG-4 container (MP4 outputs). Choose HVC1 to mark your output as HVC1. This makes your output compliant with the following specification: ISO IECJTC1 SC29 N13798 Text ISO/IEC FDIS 14496-15 3rd Edition. For these outputs, the service stores parameter set NAL units in the sample headers but not in the samples directly. For MP4 outputs, when you choose HVC1, your output video might not work properly with some down
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriteMp4PackagingTypeH265Settings>))]
public sealed class WriteMp4PackagingTypeH265Settings : OpenStringEnum<WriteMp4PackagingTypeH265Settings>
{
    private WriteMp4PackagingTypeH265Settings(string value) : base(value)
    {
    }

    public static readonly WriteMp4PackagingTypeH265Settings Hvc1 = new("HVC1");

    public static readonly WriteMp4PackagingTypeH265Settings Hev1 = new("HEV1");

    public TResult Match<TResult>(Func<TResult> onHvc1, Func<TResult> onHev1, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hvc1 => onHvc1(),
            _ when this == Hev1 => onHev1(),
            _ => otherwise(Value)
        };

    public void Match(Action onHvc1, Action onHev1, Action<string> otherwise)
    {
        if (this == Hvc1) onHvc1();
        else if (this == Hev1) onHev1();
        else otherwise(Value);
    }
}
