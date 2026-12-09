using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Four types of audio-only tracks are supported: Audio-Only Variant Stream The client can play back this audio-only stream instead of video in low-bandwidth scenarios. Represented as an EXT-X-STREAM-INF in the HLS manifest. Alternate Audio, Auto Select, Default Alternate rendition that the client should try to play back by default. Represented as an EXT-X-MEDIA in the HLS manifest with DEFAULT=YES, AUTOSELECT=YES Alternate Audio, Auto Select, Not Default Alternate rendition that the client may try to play back by default. Represented as an EXT-X-MEDIA in the HLS manifest with DEFAULT=NO, AUTOSEL
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioTrackTypeHlsSettings>))]
public sealed class AudioTrackTypeHlsSettings : OpenStringEnum<AudioTrackTypeHlsSettings>
{
    private AudioTrackTypeHlsSettings(string value) : base(value)
    {
    }

    public static readonly AudioTrackTypeHlsSettings AlternateAudioAutoSelectDefault = new(
        "ALTERNATE_AUDIO_AUTO_SELECT_DEFAULT");

    public static readonly AudioTrackTypeHlsSettings AlternateAudioAutoSelect = new("ALTERNATE_AUDIO_AUTO_SELECT");

    public static readonly AudioTrackTypeHlsSettings AlternateAudioNotAutoSelect = new(
        "ALTERNATE_AUDIO_NOT_AUTO_SELECT");

    public static readonly AudioTrackTypeHlsSettings AudioOnlyVariantStream = new("AUDIO_ONLY_VARIANT_STREAM");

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
