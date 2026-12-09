using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the AVC-Intra class of your output. The AVC-Intra class selection determines the output video bit rate depending on the frame rate of the output. Outputs with higher class values have higher bitrates and improved image quality. Note that for Class 4K/2K, MediaConvert supports only 4:2:2 chroma subsampling.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AvcIntraClass>))]
public sealed class AvcIntraClass : OpenStringEnum<AvcIntraClass>
{
    private AvcIntraClass(string value) : base(value)
    {
    }

    public static readonly AvcIntraClass Class50 = new("CLASS_50");

    public static readonly AvcIntraClass Class100 = new("CLASS_100");

    public static readonly AvcIntraClass Class200 = new("CLASS_200");

    public static readonly AvcIntraClass Class4K2K = new("CLASS_4K_2K");

    public TResult Match<TResult>(Func<TResult> onClass50,
        Func<TResult> onClass100,
        Func<TResult> onClass200,
        Func<TResult> onClass4K2K,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Class50 => onClass50(),
            _ when this == Class100 => onClass100(),
            _ when this == Class200 => onClass200(),
            _ when this == Class4K2K => onClass4K2K(),
            _ => otherwise(Value)
        };

    public void Match(Action onClass50,
        Action onClass100,
        Action onClass200,
        Action onClass4K2K,
        Action<string> otherwise)
    {
        if (this == Class50) onClass50();
        else if (this == Class100) onClass100();
        else if (this == Class200) onClass200();
        else if (this == Class4K2K) onClass4K2K();
        else otherwise(Value);
    }
}
