using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the audio frame wrapping mode for PCM tracks in MXF outputs. AUTO (default): Uses codec-appropriate defaults - BWF for H.264/AVC, AES3 for MPEG2/XDCAM. AES3: Use AES3 frame wrapping with SMPTE-compliant descriptors. This setting only takes effect when the MXF profile is OP1a.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UncompressedAudioWrapping>))]
public sealed class UncompressedAudioWrapping : OpenStringEnum<UncompressedAudioWrapping>
{
    private UncompressedAudioWrapping(string value) : base(value)
    {
    }

    public static readonly UncompressedAudioWrapping Auto = new("AUTO");

    public static readonly UncompressedAudioWrapping Aes3 = new("AES3");

    public TResult Match<TResult>(Func<TResult> onAuto, Func<TResult> onAes3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Aes3 => onAes3(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onAes3, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Aes3) onAes3();
        else otherwise(Value);
    }
}
