using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this setting to control the values that MediaConvert puts in your HLS parent playlist to control how the client player selects which audio track to play. Choose Audio-only variant stream (AUDIO_ONLY_VARIANT_STREAM) for any variant that you want to prohibit the client from playing with video. This causes MediaConvert to represent the variant as an EXT-X-STREAM-INF in the HLS manifest. The other options for this setting determine the values that MediaConvert writes for the DEFAULT and AUTOSELECT attributes of the EXT-X-MEDIA entry for the audio variant. For more information about these attri
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioTrackType>))]
public sealed class AudioTrackType : OpenStringEnum<AudioTrackType>
{
    private AudioTrackType(string value) : base(value)
    {
    }

    public static readonly AudioTrackType AlternateAudioAutoSelectDefault = new("ALTERNATE_AUDIO_AUTO_SELECT_DEFAULT");

    public static readonly AudioTrackType AlternateAudioAutoSelect = new("ALTERNATE_AUDIO_AUTO_SELECT");

    public static readonly AudioTrackType AlternateAudioNotAutoSelect = new("ALTERNATE_AUDIO_NOT_AUTO_SELECT");

    public static readonly AudioTrackType AudioOnlyVariantStream = new("AUDIO_ONLY_VARIANT_STREAM");

    public TResult Match<TResult>(Func<TResult> onAlternateAudioAutoSelectDefault,
        Func<TResult> onAlternateAudioAutoSelect,
        Func<TResult> onAlternateAudioNotAutoSelect,
        Func<TResult> onAudioOnlyVariantStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AlternateAudioAutoSelectDefault => onAlternateAudioAutoSelectDefault(),
            _ when this == AlternateAudioAutoSelect => onAlternateAudioAutoSelect(),
            _ when this == AlternateAudioNotAutoSelect => onAlternateAudioNotAutoSelect(),
            _ when this == AudioOnlyVariantStream => onAudioOnlyVariantStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onAlternateAudioAutoSelectDefault,
        Action onAlternateAudioAutoSelect,
        Action onAlternateAudioNotAutoSelect,
        Action onAudioOnlyVariantStream,
        Action<string> otherwise)
    {
        if (this == AlternateAudioAutoSelectDefault) onAlternateAudioAutoSelectDefault();
        else if (this == AlternateAudioAutoSelect) onAlternateAudioAutoSelect();
        else if (this == AlternateAudioNotAutoSelect) onAlternateAudioNotAutoSelect();
        else if (this == AudioOnlyVariantStream) onAudioOnlyVariantStream();
        else otherwise(Value);
    }
}
