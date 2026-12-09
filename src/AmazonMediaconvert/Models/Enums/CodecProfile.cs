using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the AAC profile. For the widest player compatibility and where higher bitrates are acceptable: Keep the default profile, LC (AAC-LC) For improved audio performance at lower bitrates: Choose HEV1 or HEV2. HEV1 (AAC-HE v1) adds spectral band replication to improve speech audio at low bitrates. HEV2 (AAC-HE v2) adds parametric stereo, which optimizes for encoding stereo audio at very low bitrates. For improved audio quality at lower bitrates, adaptive audio bitrate switching, and loudness control: Choose XHE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecProfile>))]
public sealed class CodecProfile : OpenStringEnum<CodecProfile>
{
    private CodecProfile(string value) : base(value)
    {
    }

    public static readonly CodecProfile Lc = new("LC");

    public static readonly CodecProfile Hev1 = new("HEV1");

    public static readonly CodecProfile Hev2 = new("HEV2");

    public static readonly CodecProfile Xhe = new("XHE");

    public TResult Match<TResult>(Func<TResult> onLc,
        Func<TResult> onHev1,
        Func<TResult> onHev2,
        Func<TResult> onXhe,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lc => onLc(),
            _ when this == Hev1 => onHev1(),
            _ when this == Hev2 => onHev2(),
            _ when this == Xhe => onXhe(),
            _ => otherwise(Value)
        };

    public void Match(Action onLc, Action onHev1, Action onHev2, Action onXhe, Action<string> otherwise)
    {
        if (this == Lc) onLc();
        else if (this == Hev1) onHev1();
        else if (this == Hev2) onHev2();
        else if (this == Xhe) onXhe();
        else otherwise(Value);
    }
}
