using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// This setting can improve the compatibility of your output with video players on obsolete devices. It applies only to DASH outputs with DRM encryption. Choose Unencrypted SEI only to correct problems with playback on older H.264 devices. Choose CENC v1 unencrypted headers to leave NAL unit headers and slice headers unencrypted for H.265 outputs, improving compatibility with strict HEVC decoders. Otherwise, keep the default setting CENC v1.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlaybackDeviceCompatibility>))]
public sealed class PlaybackDeviceCompatibility : OpenStringEnum<PlaybackDeviceCompatibility>
{
    private PlaybackDeviceCompatibility(string value) : base(value)
    {
    }

    public static readonly PlaybackDeviceCompatibility CencV1 = new("CENC_V1");

    public static readonly PlaybackDeviceCompatibility UnencryptedSei = new("UNENCRYPTED_SEI");

    public static readonly PlaybackDeviceCompatibility CencV1UnencryptedHeaders = new("CENC_V1_UNENCRYPTED_HEADERS");

    public TResult Match<TResult>(Func<TResult> onCencV1,
        Func<TResult> onUnencryptedSei,
        Func<TResult> onCencV1UnencryptedHeaders,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CencV1 => onCencV1(),
            _ when this == UnencryptedSei => onUnencryptedSei(),
            _ when this == CencV1UnencryptedHeaders => onCencV1UnencryptedHeaders(),
            _ => otherwise(Value)
        };

    public void Match(Action onCencV1,
        Action onUnencryptedSei,
        Action onCencV1UnencryptedHeaders,
        Action<string> otherwise)
    {
        if (this == CencV1) onCencV1();
        else if (this == UnencryptedSei) onUnencryptedSei();
        else if (this == CencV1UnencryptedHeaders) onCencV1UnencryptedHeaders();
        else otherwise(Value);
    }
}
