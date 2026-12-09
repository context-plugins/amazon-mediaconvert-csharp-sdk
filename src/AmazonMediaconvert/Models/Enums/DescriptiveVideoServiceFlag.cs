using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether to flag this audio track as descriptive video service (DVS) in your HLS parent manifest. When you choose Flag, MediaConvert includes the parameter CHARACTERISTICS="public.accessibility.describes-video" in the EXT-X-MEDIA entry for this track. When you keep the default choice, Don't flag, MediaConvert leaves this parameter out. The DVS flag can help with accessibility on Apple devices. For more information, see the Apple documentation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DescriptiveVideoServiceFlag>))]
public sealed class DescriptiveVideoServiceFlag : OpenStringEnum<DescriptiveVideoServiceFlag>
{
    private DescriptiveVideoServiceFlag(string value) : base(value)
    {
    }

    public static readonly DescriptiveVideoServiceFlag DontFlag = new("DONT_FLAG");

    public static readonly DescriptiveVideoServiceFlag Flag = new("FLAG");

    public TResult Match<TResult>(Func<TResult> onDontFlag, Func<TResult> onFlag, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DontFlag => onDontFlag(),
            _ when this == Flag => onFlag(),
            _ => otherwise(Value)
        };

    public void Match(Action onDontFlag, Action onFlag, Action<string> otherwise)
    {
        if (this == DontFlag) onDontFlag();
        else if (this == Flag) onFlag();
        else otherwise(Value);
    }
}
