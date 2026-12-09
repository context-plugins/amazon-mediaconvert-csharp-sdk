using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Profile to set the MPEG-2 profile for the video output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecProfileMpeg2Settings>))]
public sealed class CodecProfileMpeg2Settings : OpenStringEnum<CodecProfileMpeg2Settings>
{
    private CodecProfileMpeg2Settings(string value) : base(value)
    {
    }

    public static readonly CodecProfileMpeg2Settings Main = new("MAIN");

    public static readonly CodecProfileMpeg2Settings Profile422 = new("PROFILE_422");

    public TResult Match<TResult>(Func<TResult> onMain, Func<TResult> onProfile422, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Main => onMain(),
            _ when this == Profile422 => onProfile422(),
            _ => otherwise(Value)
        };

    public void Match(Action onMain, Action onProfile422, Action<string> otherwise)
    {
        if (this == Main) onMain();
        else if (this == Profile422) onProfile422();
        else otherwise(Value);
    }
}
