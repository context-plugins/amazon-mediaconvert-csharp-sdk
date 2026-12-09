using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Required when you enable Dolby Vision. Use Profile 5 to include frame-interleaved Dolby Vision metadata in your output. Your input must include Dolby Vision metadata or an HDR10 YUV color space. Use Profile 8.1 to include frame-interleaved Dolby Vision metadata and HDR10 metadata in your output. Your input must include Dolby Vision metadata.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProfileDolbyVision>))]
public sealed class ProfileDolbyVision : OpenStringEnum<ProfileDolbyVision>
{
    private ProfileDolbyVision(string value) : base(value)
    {
    }

    public static readonly ProfileDolbyVision Profile5 = new("PROFILE_5");

    public static readonly ProfileDolbyVision Profile81 = new("PROFILE_8_1");

    public TResult Match<TResult>(Func<TResult> onProfile5,
        Func<TResult> onProfile81,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Profile5 => onProfile5(),
            _ when this == Profile81 => onProfile81(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfile5, Action onProfile81, Action<string> otherwise)
    {
        if (this == Profile5) onProfile5();
        else if (this == Profile81) onProfile81();
        else otherwise(Value);
    }
}
